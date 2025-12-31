using BSPL.Common.Models;
using BSPL.Common.Types;
using BSPL.Domain;
using CredaData.Common;
using CredaData.Common.Model;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Json;

namespace ElectionData.Client
{
    public partial class Facade<TModel> : IFacade<TModel> where TModel : class, IModel
    {
        protected readonly string apiPath;
        protected readonly HttpClient httpClient;
        protected readonly CookieContainer cookieContainer;
        protected readonly HttpClientHandler handler;

        public Facade(IWebContextModel webContext)
        {
            var apiRelativePath = typeof(TModel).GetAttributeValue<ApiMetadataAttribute, string>(a => a.ApiPath);
            apiPath = $"{webContext.ApiBaseUrl}/{apiRelativePath}";
            cookieContainer = webContext.CookieContainer;
            handler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                UseCookies = true,
            };

            httpClient = new HttpClient(handler);
            CheckAndAddHeaders(webContext.AuthApiKey, webContext.DeviceUniqueId);
        }

        public void CheckAndAddHeaders(string authKey, string deviceId)
        {
            if (!string.IsNullOrWhiteSpace(authKey) && !string.IsNullOrWhiteSpace(deviceId))
            {
                if (!httpClient.DefaultRequestHeaders.Contains(AppConstants.API_KEY_NAME))
                {
                    httpClient.DefaultRequestHeaders.Add(AppConstants.API_KEY_NAME, authKey);
                    httpClient.DefaultRequestHeaders.Add(AppConstants.DEVICE_KEY_NAME, deviceId);
                }
            }
        }

        public async Task<LoginResponseModel> LoginService(MobileLoginModel loginModel)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync(apiPath, loginModel);
                var result = await response.Content.ReadFromJsonAsync<LoginResponseModel>();
                if (result != null && string.IsNullOrWhiteSpace(result.ErrorMessage))
                {
                    CheckAndAddHeaders(result.Apikey, loginModel.DeviceUniqueKey);
                }
                
                return result ?? new LoginResponseModel();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
     
        public async Task<List<TModel>> ListAllAsync()
        {
            return await listAllAsyncInternal();
        }

        public async Task<List<TModel>> ListAllAsync(Expression<Func<TModel, bool>> filter)
        {
            return await listAllAsyncInternal(filter.ConvertToODataFilter());
        }

        private async Task<List<TModel>> listAllAsyncInternal(string filter = "")
        {
            try
            {

                var response = await httpClient.GetAsync($"{apiPath}?$filter={filter}");
                var result = await response.Content.ReadFromJsonAsync<List<TModel>>();
                return result ?? new List<TModel>();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TModel?> GetAsync(long id)
        {
            try
            {
                var response = await httpClient.GetAsync($"{apiPath}/{id}");
                var results = await response.Content.ReadFromJsonAsync<TModel>();
                return results;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<List<TModel>> ListAllAsync(params long[] ids)
        {
            try
            {
                var response = await httpClient.GetAsync($"{apiPath}/{ids.FirstOrDefault()}");
                var results = await response.Content.ReadFromJsonAsync<List<TModel>>();
                return results ?? new List<TModel>();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<TModel> GetAsync()
        {
            try
            {
                var response = await httpClient.GetAsync($"{apiPath}");
                var results = await response.Content.ReadFromJsonAsync<TModel>();
                return results;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public int Count()
        {
            throw new NotImplementedException();
        }

        public int Count(Expression<Func<TModel, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public int Count(string field, object valueEquals)
        {
            throw new NotImplementedException();
        }

        public bool Exists(Expression<Func<TModel, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public bool Exists(string field, object valueEquals)
        {
            throw new NotImplementedException();
        }

        public TModel Get(string field, object valueEquals)
        {
            throw new NotImplementedException();
        }

        public TModel Get(Expression<Func<TModel, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public List<AutoCompleteModel> GetNameValues(string nameField, string valueField, string filterColumn = null, string filterValue = null)
        {
            throw new NotImplementedException();
        }



        public async Task<List<TModel>> ListAllAsync(string field, object valueEquals)
        {
            //try
            //{
            //    var response = await httpClient.GetAsync($"{apiPath}");
            //    var results = await response.Content.ReadFromJsonAsync<TModel>();
            //    return results;
            //}
            //catch (Exception)
            {
                return null;
            }
        }

        //public Task<List<TModel>> ListAllAsync(Func<TModel, bool> filter)
        //{
        //    throw new NotImplementedException();
        //}

        public IPaginatedList<TModel> ListPage(int pageSize, int pageNumber, Expression<Func<TModel, bool>> filter, string sortColumnAndOrder)
        {
            throw new NotImplementedException();
        }

        public IPaginatedList<TModel> ListPage<T>(int pageSize, int pageNumber, Expression<Func<TModel, bool>> filter, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        {
            throw new NotImplementedException();
        }

        public IPaginatedList<TModel> ListPage<T>(int pageSize, int pageNumber, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        {
            throw new NotImplementedException();
        }

        public IPaginatedList<TModel> ListPage(int pageSize, int pageNumber, string sortColumnAndOrder)
        {
            throw new NotImplementedException();
        }

        public IPaginatedList<TModel> ListPage(int pageSize, int pageNumber, Expression<Func<TModel, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public IPaginatedList<TModel> ListPage(int pageSize, int pageNumber)
        {
            throw new NotImplementedException();
        }

        public List<TModel> ListTop(int maxRows)
        {
            throw new NotImplementedException();
        }

        public List<TModel> ListTop<T>(int maxRows, Expression<Func<TModel, bool>> filter, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        {
            throw new NotImplementedException();
        }

        public List<TModel> ListTop<T>(int maxRows, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        {
            throw new NotImplementedException();
        }

        public List<TModel> ListTop(int maxRows, string sortColumnAndOrder)
        {
            throw new NotImplementedException();
        }

        public List<TModel> SearchBy(string field, string contains)
        {
            throw new NotImplementedException();
        }

        public List<TModel> ListAll(params long[] ids)
        {
            throw new NotImplementedException();
        }

        IPaginatedList<TModel> IFacade<TModel>.ListPage(int pageSize, int pageNumber, Expression<Func<TModel, bool>> filter, string sortColumnAndOrder)
        {
            throw new NotImplementedException();
        }

        //public IPaginatedList<TModel> ListPage<T>(int pageSize, int pageNumber, Expression<Func<TModel, bool>> filter, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        //{
        //    throw new NotImplementedException();
        //}

        //public IPaginatedList<TModel> ListPage<T>(int pageSize, int pageNumber, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        //{
        //    throw new NotImplementedException();
        //}

        IPaginatedList<TModel> IFacade<TModel>.ListPage(int pageSize, int pageNumber, string sortColumnAndOrder)
        {
            throw new NotImplementedException();
        }

        IPaginatedList<TModel> IFacade<TModel>.ListPage(int pageSize, int pageNumber, Expression<Func<TModel, bool>> filter)
        {
            throw new NotImplementedException();
        }

        IPaginatedList<TModel> IFacade<TModel>.ListPage(int pageSize, int pageNumber)
        {
            throw new NotImplementedException();
        }

        //public List<TModel> ListTop<T>(int maxRows, Expression<Func<TModel, bool>> filter, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        //{
        //    throw new NotImplementedException();
        //}

        //public List<TModel> ListTop<T>(int maxRows, Expression<Func<TModel, T>> orderBy, SortOrder order = SortOrder.Ascending)
        //{
        //    throw new NotImplementedException();
        //}

        //List<AutoCompleteModel> IFacade<TModel>.GetNameValues(string nameField, string valueField, string filterColumn, string filterValue)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
