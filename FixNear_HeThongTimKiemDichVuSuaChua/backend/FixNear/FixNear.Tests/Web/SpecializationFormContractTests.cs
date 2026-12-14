using FixNear.Features.Partners.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace FixNear.Tests.Web;

public class SpecializationFormContractTests
{
    [Fact]
    public async Task MobileRepeatedPartsBindToTheExistingWebDto()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();
        await using var provider = services.BuildServiceProvider();
        var files = new FormFileCollection { new FormFile(new MemoryStream(new byte[] { 137, 80, 78, 71 }), 0, 4, "evidence", "proof.png") };
        var form = new FormCollection(new Dictionary<string, StringValues>(StringComparer.OrdinalIgnoreCase) {
            ["serviceIds"] = new(new[] { "3", "8" }), ["experienceYears"] = "5", ["introduction"] = "Kinh nghiệm sửa chữa"
        }, files);
        var context = new DefaultHttpContext { RequestServices = provider };
        context.Request.ContentType = "multipart/form-data; boundary=fixture";
        context.Request.Form = form;
        var metadata = provider.GetRequiredService<IModelMetadataProvider>().GetMetadataForType(typeof(SpecializationChangeDto));
        var binder = provider.GetRequiredService<IModelBinderFactory>().CreateBinder(new() { Metadata = metadata, BindingInfo = new() { BindingSource = BindingSource.Form }, CacheToken = typeof(SpecializationChangeDto) });
        var values = new CompositeValueProvider {
            new FormValueProvider(BindingSource.Form, form, System.Globalization.CultureInfo.InvariantCulture),
            new FormFileValueProvider(files)
        };
        var binding = DefaultModelBindingContext.CreateBindingContext(new ActionContext { HttpContext = context }, values, metadata, null, "");
        await binder.BindModelAsync(binding);
        Assert.True(binding.Result.IsModelSet);
        var dto = Assert.IsType<SpecializationChangeDto>(binding.Result.Model);
        Assert.Equal(new[] { 3, 8 }, dto.ServiceIds);
        Assert.Equal(5, dto.ExperienceYears);
        Assert.Equal("proof.png", Assert.Single(dto.Evidence).FileName);
    }
}
