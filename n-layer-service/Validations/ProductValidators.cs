using FluentValidation;
using n_layer_core.Constants;
using static n_layer_core.Contracts.Products.Requests.ProductRequests;

namespace n_layer_service.Validations
{
    public static class ProductValidators
    {
        public class CreateProductValidator : AbstractValidator<CreateProductRequest>
        {
            public CreateProductValidator()
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithMessage(Validation.Product.Messages.NameRequired)
                    .Length(Validation.Product.Rules.NameMinLength, Validation.Product.Rules.NameMaxLength)
                        .WithMessage(Validation.Product.Messages.NameLength);

                RuleFor(x => x.Price)
                    .GreaterThan(Validation.Product.Rules.MinPriceExclusive)
                    .WithMessage(Validation.Product.Messages.PriceGreaterThanZero);

                RuleFor(x => x.Stock)
                    .InclusiveBetween(Validation.Product.Rules.StockMinCreate, Validation.Product.Rules.StockMax)
                    .WithMessage(Validation.Product.Messages.StockCreateRange);

                RuleFor(x => x.CategoryId)
                    .GreaterThan(Validation.Product.Rules.MinCategoryIdExclusive)
                    .WithMessage(Validation.Product.Messages.CategoryRequired);
            }
        }

        public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
        {
            public UpdateProductValidator()
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithMessage(Validation.Product.Messages.NameRequired)
                    .Length(Validation.Product.Rules.NameMinLength, Validation.Product.Rules.NameMaxLength)
                        .WithMessage(Validation.Product.Messages.NameLength);

                RuleFor(x => x.Price)
                    .GreaterThan(Validation.Product.Rules.MinPriceExclusive)
                    .WithMessage(Validation.Product.Messages.PriceGreaterThanZero);

                RuleFor(x => x.Stock)
                    .InclusiveBetween(Validation.Product.Rules.StockMinUpdate, Validation.Product.Rules.StockMax)
                    .WithMessage(Validation.Product.Messages.StockUpdateRange);

                RuleFor(x => x.CategoryId)
                    .GreaterThan(Validation.Product.Rules.MinCategoryIdExclusive)
                    .WithMessage(Validation.Product.Messages.CategoryRequired);
            }
        }
    }
}
