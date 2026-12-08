using DistributionSystem.API.Controllers;
using DistributionSystem.API.Hubs;
using DistributionSystem.Application.DTOs.Common;
using DistributionSystem.Application.DTOs.Product;
using DistributionSystem.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DistributionSystem.UnitTests;

public class PublicProductSearchPaginationTests
{
    [Fact]
    public async Task SearchPublicProducts_UsesRequestedPage_AndReturnsPaginationMetadata()
    {
        var product = new ProductDto
        {
            Id = Guid.NewGuid(),
            Name = "Highland Salted Butter 10g",
            SKU = "MPL001",
            UOM = "100 x 10g",
            TaxCode = "V18",
            TotalAmount = 54.35m
        };

        var service = new Mock<IProductService>();
        service
            .Setup(x => x.GetAllAsync(
                2,
                10,
                It.Is<ProductFilterRequest>(filter =>
                    filter.Search == "butter" &&
                    filter.SortBy == "name" &&
                    filter.SortDir == "asc"),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<ProductDto>
            {
                Items = [product],
                TotalCount = 23,
                Page = 2,
                PageSize = 10
            });

        var controller = new ProductController(
            service.Object,
            Mock.Of<ICustomerService>(),
            Mock.Of<IHubContext<NotificationHub>>(),
            Mock.Of<IReportService>(),
            NullLogger<ProductController>.Instance,
            Mock.Of<IFileStorageService>());

        var action = await controller.SearchPublicProducts("butter", 2, 10, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action);
        var response = Assert.IsType<ApiResponse<PagedResult<PublicProductSearchDto>>>(ok.Value);
        Assert.True(response.Success);

        var page = Assert.IsType<PagedResult<PublicProductSearchDto>>(response.Data);
        Assert.Equal(2, page.Page);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(23, page.TotalCount);
        Assert.Equal(3, page.TotalPages);
        Assert.True(page.HasPreviousPage);
        Assert.True(page.HasNextPage);

        var result = Assert.Single(page.Items);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("Highland Salted Butter 10g", result.Name);
        Assert.Equal("MPL001", result.SKU);
        Assert.Equal("100 x 10g", result.UOM);
        Assert.Equal(54.35m, result.AllIncPrice);

        service.Verify(
            x => x.GetAllAsync(
                2,
                10,
                It.IsAny<ProductFilterRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SearchPublicProducts_ClampsPageAndPageSizeToSafeValues()
    {
        var service = new Mock<IProductService>();
        service
            .Setup(x => x.GetAllAsync(
                1,
                20,
                It.IsAny<ProductFilterRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<ProductDto>
            {
                Items = [],
                TotalCount = 0,
                Page = 1,
                PageSize = 20
            });

        var controller = new ProductController(
            service.Object,
            Mock.Of<ICustomerService>(),
            Mock.Of<IHubContext<NotificationHub>>(),
            Mock.Of<IReportService>(),
            NullLogger<ProductController>.Instance,
            Mock.Of<IFileStorageService>());

        await controller.SearchPublicProducts("butter", 0, 200, CancellationToken.None);

        service.Verify(
            x => x.GetAllAsync(
                1,
                20,
                It.Is<ProductFilterRequest>(filter => filter.Search == "butter"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
