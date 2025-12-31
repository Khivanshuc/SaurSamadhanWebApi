namespace CredaData.Common.Model
{
    public class ParamModel
    {
        public long DistrictId { get; set; }
        public string StatusName { get; set; }

        public static bool TryParse(string value, IFormatProvider provider, out ParamModel paramModel)
        {
            paramModel = null;

            try
            {
                // Assuming value is in the format: "DistrictId=1&StatusName=Active"
                var queryParams = System.Web.HttpUtility.ParseQueryString(value);

                if (queryParams.AllKeys.Contains("DistrictId") && queryParams.AllKeys.Contains("StatusName"))
                {
                    paramModel = new ParamModel
                    {
                        DistrictId = int.Parse(queryParams["DistrictId"]),
                        StatusName = queryParams["StatusName"]
                    };
                    return true;
                }
            }
            catch
            {
                // Handle parsing errors
            }

            return false;
        }
    }

}
