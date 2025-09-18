using Assignment___2__MVC___Project_.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment___2__MVC___Project_.Controllers
{
    public class EventsController : Controller
    {
      
        public List<EventViewModel> GetAllEvent()
        {
            List<EventViewModel> events = new List<EventViewModel>();

            EventViewModel event1 = new EventViewModel()
            {
                EventId = 1,
                Name = "Tech Conference 2024",
                Description = "Annual technology conference",
                Date = DateTime.Now.AddDays(-10),
                Address = "Dhaka, Bangladesh",
                //assignedUser = 1,
                //CreatedDate = DateTime.Now.AddDays(-15),
                Category = "Technology"
            };

            EventViewModel event2 = new EventViewModel()
            {
                EventId = 2,
                Name = "Cultural Program",
                Description = "Traditional dance and music show",
                Date = DateTime.Now.AddDays(-5),
                Address = "Chittagong, Bangladesh",
                //AssignedUserId = 2,
                //CreatedDate = DateTime.Now.AddDays(-10),
                Category = "Culture"
            };

            EventViewModel event3 = new EventViewModel()
            {
                EventId = 3,
                Name = "Business Summit 2025",
                Description = "International business summit",
                Date = DateTime.Now.AddDays(5),
                Address = "Sylhet, Bangladesh",
                //AssignedUserId = 1,
                //CreatedDate = DateTime.Now.AddDays(-5),
                Category = "Business"
            };

            EventViewModel event4 = new EventViewModel()
            {
                EventId = 4,
                Name = "Sports Festival",
                Description = "Inter-college sports competition",
                Date = DateTime.Now.AddDays(15),
                Address = "Rajshahi, Bangladesh",
                //AssignedUserId = 3,
                //CreatedDate = DateTime.Now.AddDays(-3),
                Category = "Sports"
            };

            EventViewModel event5 = new EventViewModel()
            {
                EventId = 5,
                Name = "Educational Seminar",
                Description = "Higher education opportunities",
                Date = DateTime.Now.AddDays(20),
                Address = "Khulna, Bangladesh",
                //AssignedUserId = 4,
                //CreatedDate = DateTime.Now.AddDays(-1),
                Category = "Education"
            };

            events.Add(event1);
            events.Add(event2);
            events.Add(event3);
            events.Add(event4);
            events.Add(event5);

            return events;
        }
      

        public IActionResult AllEvent()
        {
            ViewData["header"] = "All Event";

            var events = GetAllEvent();

            return View("AllEvent", events);
            
        }

        public IActionResult UpcomingEvent()
        {
            ViewData["header"] = "UpComing Event";
            var events = GetAllEvent();
            var upcomingEvent = new List<EventViewModel>();

            foreach(var ev in events)
            {
                if(ev.Date >= DateTime.Now.Date.AddDays(1))
                {
                    upcomingEvent.Add(ev);
                }
            }
                

            return View("AllEvent", upcomingEvent);
        }
    }
}
