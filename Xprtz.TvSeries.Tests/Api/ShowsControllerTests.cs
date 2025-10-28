using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Xprtz.TvSeries.Api.Controllers;
using Xprtz.TvSeries.Application.Interfaces;
using Xprtz.TvSeries.Domain.Entities;

namespace Xprtz.TvSeries.Tests.Api;

public class ShowsControllerTests
{
    private readonly Mock<IShowRepository> _mockRepo;
    private readonly ShowsController _controller;

    public ShowsControllerTests()
    {
        _mockRepo = new Mock<IShowRepository>();
        _controller = new ShowsController(_mockRepo.Object);
    }

    [Fact]
    public async Task GetAllShows_ReturnsOk_WithListOfShows()
    {
        // Arrange
        var shows = new List<Show>
        {
            new Show
            {
                Id = Guid.NewGuid(),
                TvMazeId = 1,
                Name = "Breaking Bad",
                Language = "English",
                Premiered = new DateTime(2008, 1, 20),
                Genres = new List<string> { "Drama", "Crime", "Thriller" },
                Summary = "A high school chemistry teacher turned meth manufacturer."
            },
            new Show
            {
                Id = Guid.NewGuid(),
                TvMazeId = 2,
                Name = "Game of Thrones",
                Language = "English",
                Premiered = new DateTime(2011, 4, 17),
                Genres = new List<string> { "Drama", "Adventure", "Fantasy" },
                Summary = "Nine noble families fight for control over the lands of Westeros."
            }
        };

        _mockRepo.Setup(repo => repo.GetAllShowsAsync())
            .ReturnsAsync(shows);

        // Act
        var result = await _controller.GetAllShows();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedShows = Assert.IsAssignableFrom<IEnumerable<Show>>(okResult.Value);
        Assert.Equal(2, returnedShows.Count());
    }
}
