using Loans.Domain.Applications;
using Moq;

namespace Loan.Test;

[TestFixture]
public class LoanApplicationProcessorShould
{
    [Test]
    public void DeclineLowSalary()
    {
        LoanProduct product = new LoanProduct(99, "Loan", 5.25m);
        LoanAmount amount = new LoanAmount("USD", 200_000);
        var application = new LoanApplication(42, product, amount, "Sarah", 25, "133 Pluralsight Drive, Drapper, Utah", 64_999);
        
        var mockIdentityVerifier = new Mock<IIdentityVerifier>();
        var mockCreditScorer = new Mock<ICreditScorer>();
        
        var sut = new LoanApplicationProcessor(mockIdentityVerifier.Object, mockCreditScorer.Object);
        
        sut.Process(application);
        
        Assert.That(application.GetIsAccepted(), Is.False);
    }
    
    [Test]
    public void Accept()
    {
        LoanProduct product = new LoanProduct(99, "Loan", 5.25m);
        LoanAmount amount = new LoanAmount("USD", 200_000);
        var application = new LoanApplication(42, product, amount, "Sarah", 25, "133 Pluralsight Drive, Drapper, Utah", 69_999);
        
        var mockIdentityVerifier = new Mock<IIdentityVerifier>();
        mockIdentityVerifier.Setup(x => x.Validate("Sarah", 25, "133 Pluralsight Drive, Drapper, Utah")).Returns(true);
        
        var mockCreditScorer = new Mock<ICreditScorer>();
        mockCreditScorer.Setup(x => x.ScoreResult.ScoreValue.Score).Returns(300);
        
        var sut = new LoanApplicationProcessor(mockIdentityVerifier.Object, mockCreditScorer.Object);
        
        sut.Process(application);
        
        Assert.That(application.GetIsAccepted(), Is.True);
    }
}