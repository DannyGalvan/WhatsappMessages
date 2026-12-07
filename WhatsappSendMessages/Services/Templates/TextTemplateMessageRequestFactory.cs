using WhatsappBusiness.CloudApi;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappSendMessages.Entities.Request;

namespace WhatsappSendMessages.Services.Templates
{
    public class TextTemplateMessageRequestFactory : ITextTemplateMessageRequestFactory
    {
        private const string DefaultComponent = "body";

        public TextTemplateMessageRequest Create(TemplateRequest request)
        {
            var textTemplateMessage = new TextTemplateMessageRequest
            {
                To = request.Number,
                Template = new TextMessageTemplate
                {
                    Name = request.TemplateName,
                    Language = new TextMessageLanguage
                    {
                        Code = LanguageCode.Spanish_MEX
                    }
                }
            };

            if (request.Parameters != null)
            {
                // Meta valida el numero de parametros por componente: las variables
                // del Titulo van en "header" y las del Texto en "body".
                textTemplateMessage.Template.Components = request.Parameters
                    .GroupBy(p => string.IsNullOrWhiteSpace(p.Component)
                        ? DefaultComponent
                        : p.Component.Trim().ToLowerInvariant())
                    .Select(group => new TextMessageComponent
                    {
                        Type = group.Key,
                        Parameters = group.Select(parameter => new TextMessageParameter
                        {
                            ParameterName = parameter.ParameterName,
                            Type = parameter.Type,
                            Text = parameter.Text ?? ""
                        }).ToList()
                    })
                    .ToList();
            }

            return textTemplateMessage;
        }
    }
}
