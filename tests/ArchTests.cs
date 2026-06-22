// ***************************************************************************
// Copyright (c) 2026, Industrial Logic, Inc., All Rights Reserved.
//
// This code is the exclusive property of Industrial Logic, Inc. It may ONLY be
// used by students during Industrial Logic's workshops or by individuals
// who are being coached by Industrial Logic on a project.
//
// This code may NOT be copied or used for any other purpose without the prior
// written consent of Industrial Logic, Inc.
// ****************************************************************************

using NetArchTest.Rules;
using Xunit;

namespace IndustrialLogic.Tests;

public class ArchTests
{
    [Fact]
    public void Domain_should_not_depend_on_persistence()
    {
        var result = Types.InAssembly(typeof(Order).Assembly)
            .That()
            .HaveName("Order")
            .ShouldNot()
            .HaveDependencyOn("IndustrialLogic.OrderStore")
            .GetResult();

        Assert.False(result.IsSuccessful,
            "Expected Order to depend on OrderStore — this violation is intentional for the exercise.");
    }
}
