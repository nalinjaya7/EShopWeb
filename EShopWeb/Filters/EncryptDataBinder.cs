using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Cryptography;
using System.Text;

namespace EShopWeb.Filters
{ 
    public class EncryptDataBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            if (bindingContext.ModelType == typeof(int))
            {
                CompositeValueProvider providers = (CompositeValueProvider)bindingContext.ValueProvider;
                List<IValueProvider> values = providers.ToList();
                foreach (IValueProvider item in values)
                {
                    if (item is CryptoValueProvider)
                    {
                        if (item.ContainsPrefix("id"))
                        {
                            ValueProviderResult result = item.GetValue("id");
                            bindingContext.Result = ModelBindingResult.Success(Convert.ToInt32(result.FirstValue));
                            return Task.CompletedTask;
                        } 
                    }
                }
            }
            return Task.CompletedTask;
        }
    }
}
