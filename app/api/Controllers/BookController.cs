using Microsoft.ApplicationInsights;
using Microsoft.AspNetCore.Mvc;
using Rev.Models;
using Rev.Repositories;

namespace Rev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly TelemetryClient _telemetryClient;

        public BookController(IBookRepository bookRepository, TelemetryClient telemetryClient)
        {
            _bookRepository = bookRepository;
            _telemetryClient = telemetryClient;
        }

        [HttpGet("GetAllBooks")]
        public async Task<IActionResult> GetAllBooks()
        {
            _telemetryClient.TrackEvent("GetAllBooks Called");

            var books = await _bookRepository.GetAllBooks();

            _telemetryClient.TrackTrace($"Returned {books.Count} books");
            return Ok(books);
        }

        [HttpPost("AddBooks")]
        public async Task<IActionResult> AddBooks(Books book)
        {
            _telemetryClient.TrackEvent("AddBooks Started");

            await _bookRepository.AddBook(book);

            _telemetryClient.TrackTrace("Book added: " + book.Name);
            _telemetryClient.TrackEvent("AddBooks Completed");

            return Ok(book);
        }

        [HttpDelete("DeleteBooks")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            _telemetryClient.TrackEvent($"DeleteBooks called for ID = {id}");

            await _bookRepository.DeleteBook(id);

            _telemetryClient.TrackTrace($"Book deleted ID = {id}");

            return Ok("Deleted successfully");
        }
    }
}
