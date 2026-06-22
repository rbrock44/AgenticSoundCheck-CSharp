# Sound Check Acceptance Criteria

Your tools are working correctly when they produce these results
against the sample project in this exercise.

## Test Runner

- All 5 tests pass
- Zero failures

## Linter / Formatter

- Should detect issues in `src/Product.cs`:
  - Unused `using System.IO;`
  - Unused `using System.Collections.Generic;`
- Should be able to auto-fix formatting issues

## Type Checker / Build

- Project builds with zero errors
- (Warnings about unused code are expected and desired)

## Mutation Testing

- Should report a mutation score below 100%
- Surviving mutants are expected — the tests don't cover all edge cases
  (e.g., `GetColorFor` returning "" for unknown colors, `GetSizeFor`
  returning "" for unknown sizes, boundary conditions in DiscountCalculator)

## Dead Code Detection

- Should flag `Product.GetDiscountedPrice()` as unused
  (nothing in the codebase calls this method — `DiscountCalculator.ApplyDiscount`
  is used instead)
