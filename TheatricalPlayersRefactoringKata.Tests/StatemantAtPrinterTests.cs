using System;
using System.Collections.Generic;
using System.Threading;
using Shared.Util.Result;
using System.Threading.Tasks;
using Moq;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Application.Query;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using Xunit;

namespace TheatricalPlayersRefactoringKata.Test
{
    public class StatemantAtPrinterTests
    {
        private readonly Mock<IPlaysRepository> _playsRepositoryMock;
        private readonly Mock<IPerformanceRepository> _performanceRepositoryMock;
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly StatemantAtPrinter.Handler _handler;

        public StatemantAtPrinterTests()
        {
            _playsRepositoryMock = new Mock<IPlaysRepository>();
            _performanceRepositoryMock = new Mock<IPerformanceRepository>();
            _customerRepositoryMock = new Mock<ICustomerRepository>();
        //    _handler = new StatemantAtPrinter.Handler(
        //        _playsRepositoryMock.Object,
        //        _performanceRepositoryMock.Object,
        //    _customerRepositoryMock.Object);
        }

        [Fact]
        public async Task ReturnFail_WhenCustomerNotExist()
        {
            // Arrange
            var query = new StatemantAtPrinter.StatementAtPrinterQuery { CustomerName = "BigCo3" };
            _customerRepositoryMock.Setup(repo => repo.GetByName("BigCo3"))
                .ReturnsAsync((Customer)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Customer not exist", result.Error);
        }

        [Fact]
        public async Task ReturnSuccess_WithCorrectStatement()
        {
            // Arrange
            var customer = new Customer { Id = 1, Name = "BigCo" };
            var play = new Plays { Id = 1, Customer = customer, PlayName = "Hamlet", Gender = new Gender { Name = "Tragedy" }, Lines = 100 };
            var performance = new Performance { Audience = 50 };

            _customerRepositoryMock.Setup(repo => repo.GetByName(It.IsAny<string>()))
                .ReturnsAsync(customer);
            _playsRepositoryMock.Setup(repo => repo.GetByCustomer(It.IsAny<int>()))
                .ReturnsAsync(new List<Plays> { play });
            _performanceRepositoryMock.Setup(repo => repo.GetById(It.IsAny<int>()))
                .ReturnsAsync(new List<Performance> { performance });

            // Act
            var result = await _handler.Handle(new StatemantAtPrinter.StatementAtPrinterQuery { CustomerName = "BigCo" }, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GenerateCorrectPrint()
        {
            // Arrange
            var customer = new Customer { Id = 1, Name = "BigCo" };
            var play = new Plays { Id = 1, Customer = customer, PlayName = "Othello", Gender = new Gender { Name = "Tragedy" }, Lines = 150 };
            var performance = new Performance { Audience = 60 };

            _customerRepositoryMock.Setup(repo => repo.GetByName(It.IsAny<string>()))
                .ReturnsAsync(customer);
            _playsRepositoryMock.Setup(repo => repo.GetByCustomer(It.IsAny<int>()))
                .ReturnsAsync(new List<Plays> { play });
            _performanceRepositoryMock.Setup(repo => repo.GetById(It.IsAny<int>()))
                .ReturnsAsync(new List<Performance> { performance });

            var expectedPrint = "Statement for BigCo\nOthello: $XXX.XX (60 seats)\nAmount owed is $XXX.XX\nYou earned X credits";

            // 

            var result = await _handler.Handle(new StatemantAtPrinter.StatementAtPrinterQuery { CustomerName = "BigCo" }, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result);
        }
    }
}
