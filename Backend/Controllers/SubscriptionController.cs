
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubscriberAPI.Data;
using SubscriberAPI.Models;

namespace SubscriberAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubscriptionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/subscriptions
        // Retrieve all subscribers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Subscriber>>> GetSubscribers()
        {
            var subscribers = await _context.Subscribers.ToListAsync();

            return Ok(subscribers);
        }

        // GET: api/subscriptions/1
        // Retrieve subscriber by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Subscriber>> GetSubscriber(int id)
        {
            var subscriber = await _context.Subscribers.FindAsync(id);

            if (subscriber == null)
            {
                return NotFound("Subscriber not found");
            }

            return Ok(subscriber);
        }

        // POST: api/subscriptions
        // Create a new subscriber
        [HttpPost]
        public async Task<ActionResult<Subscriber>> CreateSubscriber(
            Subscriber subscriber)
        {
            _context.Subscribers.Add(subscriber);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetSubscriber),
                new { id = subscriber.Id },
                subscriber
            );
        }

        // PUT: api/subscriptions/1
        // Update existing subscriber
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubscriber(
            int id, Subscriber subscriber)
        {
            if (id != subscriber.Id)
            {
                return BadRequest("ID mismatch");
            }

            var existingSubscriber =
                await _context.Subscribers.FindAsync(id);

            if (existingSubscriber == null)
            {
                return NotFound("Subscriber not found");
            }

            existingSubscriber.Name = subscriber.Name;
            existingSubscriber.LastName = subscriber.LastName;
            existingSubscriber.Email = subscriber.Email;
            existingSubscriber.Comment = subscriber.Comment;
            existingSubscriber.Age = subscriber.Age;

            await _context.SaveChangesAsync();

            return Ok(existingSubscriber);
        }

        // DELETE: api/subscriptions/1
        // Delete subscriber
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubscriber(int id)
        {
            var subscriber =
                await _context.Subscribers.FindAsync(id);

            if (subscriber == null)
            {
                return NotFound("Subscriber not found");
            }

            _context.Subscribers.Remove(subscriber);

            await _context.SaveChangesAsync();

            return Ok("Subscriber deleted successfully");
        }
    }
}
