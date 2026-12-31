using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using NDRSquad;

public sealed class FormationAndConfigurationTests
{
    private readonly List<GameObject> objects = new List<GameObject>();
    private Transform ObjectAt(Vector3 position)
    {
        var obj = new GameObject("TestObject");
        objects.Add(obj);
        obj.transform.position = position;
        return obj.transform;
    }

    [TearDown] public void CleanUp()
    {
        foreach (var obj in objects)
            if (obj != null) Object.DestroyImmediate(obj);
        objects.Clear();
    }

    [Test] public void LinePositionsAreCenteredAndSpaced()
    {
        var target = ObjectAt(new Vector3(4, 2, 8));
        var units = new List<Transform> { ObjectAt(Vector3.zero), ObjectAt(Vector3.zero), ObjectAt(Vector3.zero) };
        new LineFormation().SetPositions(units, target);
        Assert.That(units[0].position, Is.EqualTo(target.position + Vector3.left * 2f));
        Assert.That(units[1].position, Is.EqualTo(target.position));
        Assert.That(units[2].position, Is.EqualTo(target.position + Vector3.right * 2f));
    }

    [Test] public void ColumnPositionsHaveDistinctOffsets()
    {
        var target = ObjectAt(new Vector3(7, 0, 3));
        var units = new List<Transform> { ObjectAt(Vector3.zero), ObjectAt(Vector3.zero), ObjectAt(Vector3.zero) };
        new ColumnFormation().SetPositions(units, target);
        for (int i = 0; i < units.Count; i++)
            Assert.That(units[i].position, Is.EqualTo(target.position + Vector3.forward * (2f * i)));
    }

    [Test] public void CirclePositionsHaveEqualRadius()
    {
        var target = ObjectAt(new Vector3(3, 5, 6));
        var units = new List<Transform> { ObjectAt(Vector3.zero), ObjectAt(Vector3.zero), ObjectAt(Vector3.zero), ObjectAt(Vector3.zero) };
        new CircleFormation().SetPositions(units, target);
        foreach (var unit in units)
            Assert.That(Vector3.Distance(unit.position, target.position), Is.EqualTo(2f).Within(0.001f));
    }

    [Test] public void SquarePositionsAreUnique()
    {
        var target = ObjectAt(Vector3.zero);
        var units = new List<Transform> { ObjectAt(Vector3.zero), ObjectAt(Vector3.zero), ObjectAt(Vector3.zero), ObjectAt(Vector3.zero) };
        new SquareFormation().SetPositions(units, target);
        Assert.That(new HashSet<Vector3>(units.ConvertAll(u => u.position)).Count, Is.EqualTo(4));
    }

    [Test] public void SingleElementLayoutStaysAtTarget()
    {
        var target = ObjectAt(new Vector3(12, 4, 1));
        var unit = ObjectAt(Vector3.zero);
        new WedgeFormation().SetPositions(new List<Transform>{unit}, target);
        Assert.That(unit.position, Is.EqualTo(target.position));
    }

    [Test] public void EmptyLayoutDoesNotThrow()
    {
        var target = ObjectAt(Vector3.zero);
        Assert.DoesNotThrow(() => new LineFormation().SetPositions(new List<Transform>(), target));
        Assert.DoesNotThrow(() => new WedgeFormation().SetPositions(new List<Transform>(), target));
        Assert.DoesNotThrow(() => new CircleFormation().SetPositions(new List<Transform>(), target));
        Assert.DoesNotThrow(() => new SquareFormation().SetPositions(new List<Transform>(), target));
    }

    [Test] public void ConfigurationDefaultsArePositive()
    {
        var pattern = ScriptableObject.CreateInstance<SquadPattern>();
        try
        {
            Assert.That(pattern.squadSize, Is.GreaterThan(0));
            Assert.That(pattern.spacing, Is.GreaterThan(0));
        }
        finally { Object.DestroyImmediate(pattern); }
    }
}
