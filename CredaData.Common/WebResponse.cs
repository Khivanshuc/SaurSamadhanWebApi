using CredaData.Common.Model;

namespace CredaData.Common
{
    public static class WebResponse
    {
        public static WebResponseModel<T> Success<T>(T model, string message = "")
        {
            return new WebResponseModel<T>() { Data = model, SucessMessage = message };
        }

        public static WebResponseModel<T> Error<T>(string error)
        {
            return new WebResponseModel<T>() { ErrorMessage = error };
        }
    }
}
