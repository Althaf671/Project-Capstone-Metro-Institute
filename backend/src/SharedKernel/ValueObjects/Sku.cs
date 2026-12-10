using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Constants;
using Handcraft.Api.SharedKernel.Errors;

namespace Handcraft.Api.SharedKernel.ValueObjects;

public sealed class Sku : ValueObjectBase
{
    public string Value { get; private set; } = string.Empty;

    private Sku() { }

    private Sku(string value)
    {
        Value = value;
    }

    public static Result<Sku> Create(string value)
    {
        value = value.Trim().ToUpperInvariant();

        var validated = Validate(value);
        if (validated.IsFailure)
            return Result<Sku>.Failure(validated.Error);

        return Result<Sku>.Success(
            new Sku(value));
    }

    private static Result Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result.Failure(SkuErrors.Required);

        if (!SkuConstant.ValidSkuPattern().IsMatch(value))
            return Result.Failure(SkuErrors.InvalidFormat);

        return Result.Success;
    }

    public override string ToString() => Value;

    public override IEnumerable<object> GetAtomicValue()
    {
        yield return Value;
    }


}