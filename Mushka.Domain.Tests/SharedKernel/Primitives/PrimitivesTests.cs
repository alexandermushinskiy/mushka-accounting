using System;
using System.Collections.Generic;
using FluentAssertions;
using Mushka.Domain.SharedKernel.Primitives;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.Primitives;

public class PrimitivesTests
{
    [Fact]
    public void Entity_WithSameTypeAndId_AreEqual()
    {
        var id = Guid.NewGuid();
        var a = new TestEntity(id);
        var b = new TestEntity(id);

        a.Should().Be(b);
        (a == b).Should().BeTrue();
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Entity_WithDifferentIds_AreNotEqual()
    {
        (new TestEntity(Guid.NewGuid()) != new TestEntity(Guid.NewGuid())).Should().BeTrue();
    }

    [Fact]
    public void Entity_OfDifferentTypes_WithSameId_AreNotEqual()
    {
        var id = Guid.NewGuid();

        new TestEntity(id).Equals(new OtherEntity(id)).Should().BeFalse();
    }

    [Fact]
    public void Entity_Transient_IsEqualOnlyToItself()
    {
        var a = new TestEntity(Guid.Empty);
        var b = new TestEntity(Guid.Empty);

        a.IsTransient().Should().BeTrue();
        a.Equals(a).Should().BeTrue();
        a.Equals(b).Should().BeFalse();
    }

    [Fact]
    public void Entity_ComparedWithNull_IsNotEqual()
    {
        var entity = new TestEntity(Guid.NewGuid());

        entity.Equals(null).Should().BeFalse();
        (entity == null).Should().BeFalse();
        ((TestEntity?)null == null).Should().BeTrue();
    }

    [Fact]
    public void ValueObject_OfDifferentTypes_WithSameComponents_AreNotEqual()
    {
        new TestValue(1).Equals(new OtherValue(1)).Should().BeFalse();
        new TestValue(1).Should().Be(new TestValue(1));
    }

    [Fact]
    public void ValueObject_ComparedWithNull_IsNotEqual()
    {
        var value = new TestValue(1);

        value.Equals(null).Should().BeFalse();
        (value == null).Should().BeFalse();
        ((TestValue?)null == null).Should().BeTrue();
    }

    [Fact]
    public void DomainEvent_GetsUniqueIdAndDate()
    {
        var before = DateTime.Now;

        var first = new TestEvent();
        var second = new TestEvent();

        first.EventId.Should().NotBeEmpty();
        first.EventId.Should().NotBe(second.EventId);
        first.EventDate.Should().BeOnOrAfter(before);
    }

    private sealed class TestEntity : Entity
    {
        public TestEntity(Guid id) => Id = id;
    }

    private sealed class OtherEntity : Entity
    {
        public OtherEntity(Guid id) => Id = id;
    }

    private sealed class TestValue(int value) : ValueObject
    {
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return value;
        }
    }

    private sealed class OtherValue(int value) : ValueObject
    {
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return value;
        }
    }

    private sealed record TestEvent : DomainEvent;
}
