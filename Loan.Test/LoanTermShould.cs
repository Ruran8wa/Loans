using Loans.Domain.Applications;

namespace Loan.Test;

[TestFixture]
public class LoanTermShould
{
    [Test]
    public void returnTermInMonths()
    {
        var sut = new LoanTerm(1);
        
        Assert.That(sut.ToMonths(), Is.EqualTo(12));
    }

    [Test]
    public void StoreYears()
    {
      var sut = new LoanTerm(1);

      Assert.That(sut.Years, Is.EqualTo(1));
    }  
}
