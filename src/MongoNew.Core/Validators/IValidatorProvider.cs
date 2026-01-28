using FluentValidation;

namespace MongoNew.Core.Validators;

public interface IValidatorProvider
{
    IValidator<TPlugin> For<TPlugin>()
        where TPlugin : class;
}
