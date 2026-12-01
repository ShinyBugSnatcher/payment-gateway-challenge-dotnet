using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Extensions;

public static class ModelValidationExtension
{
    public static IMvcBuilder AddPaymentValidation(
        this IMvcBuilder builder)
    {
        return builder.ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = _ =>
                new BadRequestObjectResult(
                    new RejectedPaymentResponse
                    {
                        Errors = new[]
                        {
                            "The payment request contains invalid or missing data."
                        }
                    });
        });
    }
}