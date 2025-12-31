using System.Linq.Expressions;
using System.Reflection;

namespace CredaDataApi.Utils
{
    public static class ExpressionEx
    {
        public static Expression<Func<T, TResult>> And<T, TResult>(this Expression<Func<T, TResult>> expr1, Expression<Func<T, TResult>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, TResult>>(Expression.AndAlso(expr1.Body, invokedExpr), expr1.Parameters);
        }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, invokedExpr), expr1.Parameters);
        }

        public static Expression<Func<T, bool>> GetContainsExpression<T>(string propertyName, string propertyValue)
        {
            var parameterExp = Expression.Parameter(typeof(T), "type");
            var propertyExp = Expression.Property(parameterExp, propertyName);
            MethodInfo method = typeof(string).GetMethod("Contains", [typeof(string)]);
            var someValue = Expression.Constant(propertyValue, typeof(string));
            var containsMethodExp = Expression.Call(propertyExp, method, someValue);

            return Expression.Lambda<Func<T, bool>>(containsMethodExp, parameterExp);
        }

        public static Expression<Func<T, bool>> ODataFiletrToLinqExpression<T>(string odataFilterString)
        {
            if (odataFilterString.Contains(" and "))
            {
                var andIndex = odataFilterString.IndexOf(" and ");
                var leftExpression = ODataFiletrToLinqExpression<T>(odataFilterString.Substring(0, andIndex));
                var rightExpression = ODataFiletrToLinqExpression<T>(odataFilterString.Substring(andIndex + 5));
                return leftExpression.And(rightExpression);
            }
            else if (odataFilterString.Contains(" or "))
            {
                var orIndex = odataFilterString.IndexOf(" or ");
                var leftExpression = ODataFiletrToLinqExpression<T>(odataFilterString.Substring(0, orIndex));
                var rightExpression = ODataFiletrToLinqExpression<T>(odataFilterString.Substring(orIndex + 4));
                return leftExpression.Or(rightExpression);
            }
            else if (odataFilterString.Contains("contains"))
            {
                var openBracketIndex = odataFilterString.IndexOf("(");
                var closeBracketIndex = odataFilterString.IndexOf(")");
                var propAndConst = odataFilterString.Substring(openBracketIndex + 1, closeBracketIndex - openBracketIndex - 1);
                var propName = propAndConst.Split(',')[0];
                var propValue = propAndConst.Split(',')[1].Trim('\'');
                return GetContainsExpression<T>(propName, propValue);
            }

            var parts = odataFilterString.Split(' ');
            if (parts.Length != 3)
            {
                throw new ArgumentException("Invalid OData filter string format.");
            }

            var propertyName = parts[0];
            var propertyInfo = typeof(T).GetProperty(propertyName);
            var operatorString = parts[1];
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, propertyName);

            // Get the value and type of the comparison constant
            (object? value, Type type) = parts[2].GetValueAccordingToMemberType(property.Member);
            var constant = Expression.Constant(value, type);

            // Check if the property is nullable
            var isNullable = Nullable.GetUnderlyingType(property.Type) != null;

            // Get the operator expression function
            var operatorExpression = GetOperatorExpression(operatorString);

            Expression body;
            if (isNullable)
            {
                // If property is nullable, convert constant to Nullable<T> type
                var nullableType = typeof(Nullable<>).MakeGenericType(Nullable.GetUnderlyingType(property.Type));
                var convertedConstant = Expression.Convert(constant, nullableType);

                // Convert property to nullable if it's a value type
                var convertedProperty = Expression.Convert(property, nullableType);

                // Apply comparison between nullable property and converted constant
                body = operatorExpression(convertedProperty, convertedConstant);
            }
            else
            {
                // If property is not nullable, directly apply comparison
                body = operatorExpression(property, constant);
            }

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }

        private static (object? Value, Type Type) GetValueAccordingToMemberType(this string value, MemberInfo memberInfo)
        {
            var memberInfoStr = memberInfo.ToString() ?? string.Empty;
            if (memberInfoStr.Contains("Int32"))
            {
                return (int.Parse(value), typeof(int)); // Return the parsed integer value along with its type.
            }
            else if (memberInfoStr.Contains("Int64"))
            {
                return (long.Parse(value), typeof(long)); // Return the parsed long value along with its type.
            }
            else
            {
                return (value.Trim('\''), typeof(string)); // Return the original value along with its type as string.
            }
        }

        private static Func<Expression, Expression, BinaryExpression> GetOperatorExpression(string operatorString)
        {
            switch (operatorString.ToLower())
            {
                case "eq":
                    return Expression.Equal;
                case "ne":
                    return Expression.NotEqual;
                case "gt":
                    return Expression.GreaterThan;
                case "ge":
                    return Expression.GreaterThanOrEqual;
                case "lt":
                    return Expression.LessThan;
                case "le":
                    return Expression.LessThanOrEqual;
                default:
                    throw new ArgumentException($"Unsupported operator: {operatorString}");
            }
        }

    }
}
