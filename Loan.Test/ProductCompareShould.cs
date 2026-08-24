using Loans.Domain.Applications;

namespace Loan.Test;

using System.Collections.Generic;

[TestFixture]
public class ProductCompareShould
{
    [Test]
    public void ReturnCorrectNumberOfComparisons()
    {
        var product = new List<LoanProduct>
        {
            new LoanProduct(1, "a", 1),
            new LoanProduct(2, "b", 2),
            new LoanProduct(3, "c", 3),
        };

        var sut = new ProductComparer(new LoanAmount("USD", 200_000m), product);

        List<MonthlyRepaymentComparison> comparison = sut.CompareMonthlyRepayments(new LoanTerm(30));

        Assert.That(comparison, Has.Exactly(3).Items);
    }

    [Test]
    public void NotAllowZeroYears()
    {
        Assert.That(() => new LoanTerm(0), Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}