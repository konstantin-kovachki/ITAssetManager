using AutoMapper;


namespace ITAssetManager.Services.AutoMapping
{
    public interface IHaveCustomMappings
    {
        void CreateMappings(IProfileExpression configuration);
    }
}
