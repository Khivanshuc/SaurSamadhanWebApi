namespace CredaData.Common.Model
{
    public class WebResponseModel<T>
    {
        public string SucessMessage { get; set; }
        public string ErrorMessage { get; set; }
        public string OtherData { get; set; }
        public T Data { get; set; }
    }
}
