using EMS.Application.Common;
using EMS.Application.DTOs;
using EMS.Application.Interfaces;
using EMS.Application.Services;
using EMS.Domain.Entities;
using FluentAssertions;
using Moq;

namespace EMS.Tests.Services;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _repoMock = new();
    private readonly EmployeeService _sut;

    public EmployeeServiceTests() => _sut = new EmployeeService(_repoMock.Object);

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var employees = new List<Employee>
        {
            new() { EmployeeId = 1, FirstName = "John", LastName = "Doe", Email = "j@x.com",
                    Department = "Engineering", Designation = "Dev", EmployeeCode = "EMP001" }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<EmployeeFilterDto>()))
            .ReturnsAsync(new PagedResult<Employee> { Data = employees, TotalCount = 1, Page = 1, PageSize = 10 });

        var result = await _sut.GetAllAsync(new EmployeeFilterDto());

        result.TotalCount.Should().Be(1);
        result.Data.Should().HaveCount(1);
        result.Data.First().FirstName.Should().Be("John");
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenEmailExists()
    {
        _repoMock.Setup(r => r.GetByEmailAsync("dup@x.com"))
            .ReturnsAsync(new Employee { EmployeeId = 99 });

        var act = async () => await _sut.CreateAsync(new CreateEmployeeDto
        {
            EmployeeCode = "EMP099",
            FirstName = "Test",
            LastName = "User",
            Email = "dup@x.com",
            Department = "IT",
            Designation = "Dev",
            JoiningDate = DateTime.Today
        }, "admin");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*email*");
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenCodeExists()
    {
        _repoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((Employee?)null);
        _repoMock.Setup(r => r.GetByCodeAsync("EMP001")).ReturnsAsync(new Employee { EmployeeId = 5 });

        var act = async () => await _sut.CreateAsync(new CreateEmployeeDto
        {
            EmployeeCode = "EMP001",
            FirstName = "Test",
            LastName = "User",
            Email = "unique@x.com",
            Department = "IT",
            Designation = "Dev",
            JoiningDate = DateTime.Today
        }, "admin");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*code*");
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Employee?)null);
        var result = await _sut.GetByIdAsync(999);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMappedDto()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Employee
        {
            EmployeeId = 1, FirstName = "Alice", LastName = "Smith",
            Email = "alice@x.com", Department = "HR", Designation = "Manager",
            EmployeeCode = "EMP001", JoiningDate = DateTime.Today, IsActive = true
        });

        var result = await _sut.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.FullName.Should().Be("Alice Smith");
        result.Department.Should().Be("HR");
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        var result = await _sut.DeleteAsync(1);
        result.Should().BeTrue();
        _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Employee?)null);
        var result = await _sut.UpdateAsync(99, new UpdateEmployeeDto(), "admin");
        result.Should().BeNull();
    }
}
