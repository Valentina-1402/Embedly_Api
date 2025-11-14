using System.ComponentModel.DataAnnotations;

namespace VirtualAccountPortal.Shared.Responses
{
    [Serializable]
    public class ServiceResponse<T>
    {
        public List<ValidationResult> ValidationErrors { get; set; } = new List<ValidationResult>();

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public T Data { get; set; } = default;

        public string? Message { get; set; }
        public string? ErrorCode { get; set; }

        public string this[string columnName]
        {
            get
            {
                string columnName2 = columnName;
                ValidationResult validationResult = ValidationErrors.FirstOrDefault((r) => r.MemberNames.FirstOrDefault() == columnName2);
                if (validationResult != null)
                {
                    return validationResult.ErrorMessage;
                }

                return string.Empty;
            }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ErrorMessages
        {
            get
            {
                var result = ValidationErrors.Select((c) => c.ErrorMessage).ToList();
                if (result == null || result.Count == 0)
                {
                    return null;
                }
                else
                {
                    return result;
                }
            }
        }

        public bool HasError
        {
            get
            {
                if (ValidationErrors.Count > 0)
                {
                    return true;
                }

                return false;
            }
        }

        public ServiceResponse()
        {
        }

        public ServiceResponse(T data, string message = "", string? errorCode = "")
        {
            Data = data;
            Message = message;
            ErrorCode = errorCode;
        }

        public ServiceResponse(string errorMessage)
        {
            AddError(errorMessage);
        }

        public ServiceResponse(List<string> errorMessage)
        {
            errorMessage.ForEach(delegate (string x)
            {
                AddError(x);
            });
        }

        public void AddError(string error)
        {
            ValidationErrors.Add(new ValidationResult(error));
        }

        public void AddError(ValidationResult validationResult)
        {
            ValidationErrors.Add(validationResult);
        }

        public void AddError(IEnumerable<ValidationResult> validationResults)
        {
            ValidationErrors.AddRange(validationResults);
        }
    }
}