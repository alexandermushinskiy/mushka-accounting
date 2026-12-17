using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Infrastructure.Database.Constants;
using System.Linq.Expressions;

namespace Mushka.Infrastructure.Database.Extensions;

internal static class EntityTypeBuilderExtensions
{
    public static PropertyBuilder<Quantity> ConfigureQuantity<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Quantity>> propertyExpression)
        where TEntity : class
    {
        return builder.Property(propertyExpression)
            .HasConversion(v => v.Value, v => new Quantity(v));
    }

    public static PropertyBuilder<Quantity> ConfigureQuantity<TOwner, TDependent>(
        this OwnedNavigationBuilder<TOwner, TDependent> builder,
        Expression<Func<TDependent, Quantity>> propertyExpression)
        where TOwner : class
        where TDependent : class
    {
        return builder.Property(propertyExpression)
            .HasConversion(v => v.Value, v => new Quantity(v));
    }

    public static PropertyBuilder<Sku> ConfigureSku<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Sku>> propertyExpression)
        where TEntity : class
    {
        return builder.Property(propertyExpression)
            .HasConversion(v => v.Value, v => new Sku(v))
            .HasMaxLength(ColumnSize.Small);
    }

    public static PropertyBuilder<Sku> ConfigureSku<TOwner, TDependent>(
        this OwnedNavigationBuilder<TOwner, TDependent> builder,
        Expression<Func<TDependent, Sku>> propertyExpression)
        where TOwner : class
        where TDependent : class
    {
        return builder.Property(propertyExpression)
            .HasConversion(v => v.Value, v => new Sku(v))
            .HasMaxLength(ColumnSize.Small);
    }

    public static PropertyBuilder<Money> ConfigureMoney<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Money>> propertyExpression,
        string? columnName = null)
        where TEntity : class
    {
        var defaultColumnName = ((MemberExpression)propertyExpression.Body).Member.Name;

        return builder.Property(propertyExpression)
            .HasConversion(
                v => v.Value,
                v => new Money(v))
            .HasColumnName(columnName ?? defaultColumnName)
            .HasPrecision(18, 2);
    }

    public static PropertyBuilder<Money> ConfigureMoney<TOwner, TDependent>(
        this OwnedNavigationBuilder<TOwner, TDependent> builder,
        Expression<Func<TDependent, Money>> propertyExpression,
        string? columnName = null)
        where TOwner : class
        where TDependent : class
    {
        var defaultColumnName = ((MemberExpression)propertyExpression.Body).Member.Name;

        return builder.Property(propertyExpression)
            .HasConversion(v => v.Value, v => new Money(v))
            .HasColumnName(columnName ?? defaultColumnName)
            .HasPrecision(18, 2);
    }
}
