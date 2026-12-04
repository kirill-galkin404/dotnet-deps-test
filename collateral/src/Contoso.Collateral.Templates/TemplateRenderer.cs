using DotLiquid;

namespace Contoso.Collateral.Templates
{
    public static class TemplateRenderer
    {
        public static string Render(string source, object model)
        {
            Template template = Template.Parse(source);
            return template.Render(Hash.FromAnonymousObject(model));
        }
    }
}
