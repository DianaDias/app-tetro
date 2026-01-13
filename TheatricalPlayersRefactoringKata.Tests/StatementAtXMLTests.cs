using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant;
using TheatricalPlayersRefactoringKata.Application.Query;
using TheatricalPlayersRefactoringKata.Application.Statemant.StatemantExport;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using Xunit;

namespace TheatricalPlayersRefactoringKata.Tests
{
    public class StatementAtXMLTests
    {
        private readonly Mock<IStatementCalculator> _statementCalculatorMock;
        private readonly Mock<XmlStatementExporter> _exporteMock;
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly StatemantAtXML.StatementAtXmlHandler _handler;

        public StatementAtXMLTests()
        {
            _exporteMock = new Mock<XmlStatementExporter>();
            _statementCalculatorMock = new Mock<IStatementCalculator>();
            _customerRepositoryMock = new Mock<ICustomerRepository>();

            var customer = new Customer
            {
                CreatedAt = System.DateTime.Parse("01-12-2024"),
                Email = "teste@gmail.teste",
                Name  = "name",
                Plays = null
            };


            _handler = new StatemantAtXML.StatementAtXmlHandler(
                _customerRepositoryMock.Object,
                _statementCalculatorMock.Object,
                _exporteMock.Object
            );
        }

        [Fact]
        public async Task Fail_WhenCustomerNotExist()
        {
            // Arrange
            var query = new StatemantAtXML.StatementAtXMLQuery { CustomerName = "BigCo3" };
            _customerRepositoryMock.Setup(repo => repo.GetByName("BigCo3"))
                .ReturnsAsync((Customer)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Customer not exist", result.Error);
        }

        //[Fact]
        //public async Task ReturnSuccess_WithCorrectStatement()
        //{
        //    // Arrange
        //    var customer = new Customer { Id = 1, Name = "BigCo" };
        //    var play = new Plays { Id = 1, Customer = customer, PlayName = "Hamlet", Gender = new Gender { Name = "Tragedy" }, Lines = 100 };
        //    var performance = new Performance { Audience = 50 };

        //    _customerRepositoryMock.Setup(repo => repo.GetByName(It.IsAny<string>()))
        //        .ReturnsAsync(customer);
        //    _playsRepositoryMock.Setup(repo => repo.GetByCustomer(It.IsAny<int>()))
        //        .ReturnsAsync(new List<Plays> { play });
        //    _performanceRepositoryMock.Setup(repo => repo.GetById(It.IsAny<int>()))
        //        .ReturnsAsync(new List<Performance> { performance });

        //    // Act
        //    var result = await _handler.Handle(new StatemantAtXML.StatementAtXMLQuery { CustomerName = "BigCo" }, CancellationToken.None);

        //    // Assert
        //    Assert.True(result.IsSuccess);
        //    Assert.NotNull(result);
        //}

        //// ATENÇÃO: DÁ ERRO, POIS NÃO CONSEGUE ACHAR O DIREOTRIO DO ARQUIVO
        //[Fact]
        //public async Task Success_WhenXmlIsGenerated()
        //{
        //    // Arrange
        //    var customer = new Customer { Id = 1, Name = "BigCo" };
        //    var play = new Plays { Id = 1, Customer = customer, PlayName = "Hamlet", Gender = new Gender { Name = "Tragedy" } };
        //    var performance = new Performance { Audience = 55 };

        //    _customerRepositoryMock.Setup(repo => repo.GetByName("BigCo")).ReturnsAsync(customer);
        //    _playsRepositoryMock.Setup(repo => repo.GetByCustomer(customer.Id)).ReturnsAsync(new List<Plays> { play });
        //    _performanceRepositoryMock.Setup(repo => repo.GetById(play.Id)).ReturnsAsync(new List<Performance> { performance });

        //    // Act
        //    var result = await _handler.Handle(new StatemantAtXML.StatementAtXMLQuery { CustomerName = "BigCo" }, CancellationToken.None);

        //    // Assert
        //    Assert.True(result.IsSuccess);
        //    Assert.Equal("Generated XML", result.Data);
        //}
    }
}
