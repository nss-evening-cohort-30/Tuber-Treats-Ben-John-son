using TuberTreats.Models;
using TuberTreats.Models.DTOs;


var builder = WebApplication.CreateBuilder(args);





List<Topping> toppings = new List<Topping>()
{
 new Topping { Id = 1, Name = "Butter" },
            new Topping { Id = 2, Name = "Sour Cream" },
            new Topping { Id = 3, Name = "Chives" },
            new Topping { Id = 4, Name = "Cheddar Cheese" },
            new Topping { Id = 5, Name = "Bacon Bits" },
            new Topping { Id = 6, Name = "Broccoli" },
            new Topping { Id = 7, Name = "Jalapeños" },
            new Topping { Id = 8, Name = "Gravy" },
            new Topping { Id = 9, Name = "Pulled Pork" },
            new Topping { Id = 10, Name = "Chili" }
};


List<TuberOrder> orders = new List<TuberOrder>()
{

new TuberOrder
            {
                Id = 1,
                CustomerId = 2,
                TuberDriverId = 2,
                OrderPlacedOnDate = DateTime.Now.AddHours(-5),
                DeliveredOnDate = DateTime.Now.AddHours(-3),
               Toppings = new List<Topping>()
            },
            new TuberOrder
            {
                Id = 2,
                CustomerId = 10,
                TuberDriverId = 4,
                OrderPlacedOnDate = DateTime.Now.AddHours(-8),
                DeliveredOnDate = DateTime.Now.AddHours(-6),
              Toppings = new List<Topping>()
            },
            new TuberOrder
            {
                Id = 3,
                CustomerId = 3,
                TuberDriverId = 1,
                OrderPlacedOnDate = DateTime.Now.AddDays(-1),
                DeliveredOnDate = DateTime.Now.AddDays(-1).AddHours(2),
               Toppings = new List<Topping>()
            },
            new TuberOrder
            {
                Id = 4,
                CustomerId = 4,
                TuberDriverId = 3,
                OrderPlacedOnDate = DateTime.Now.AddHours(-2),
                DeliveredOnDate = DateTime.Now,
              Toppings = new List<Topping>()
            },

new TuberOrder
            {
                Id = 5,
                CustomerId = 5,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                Toppings = new List<Topping>()
            },
            new TuberOrder
            {
                Id = 6,
                CustomerId = 3,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                Toppings = new List<Topping>()
            },
            new TuberOrder
            {
                Id = 7,
                CustomerId = 2,
                TuberDriverId = 3,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                Toppings = new List<Topping>()
            },
            new TuberOrder
            {
                Id = 8,
                CustomerId = 6,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
               Toppings = new List<Topping>()
            },
                  new TuberOrder
            {
                Id = 9,
                CustomerId = 1,
                TuberDriverId = 1,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
               Toppings = new List<Topping>()
            },
                  new TuberOrder
            {
                Id = 10,
                CustomerId = 2,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                Toppings = new List<Topping>()
            },
                  new TuberOrder
            {
                Id = 11,
                CustomerId = 6,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                Toppings = new List<Topping>()
            },
                  new TuberOrder
            {
                Id = 12,
                CustomerId = 6,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                Toppings = new List<Topping>()
            },
};

List<Customer> customers = new List<Customer>()
{

new Customer
            {
                Id = 101,
                Name = "Alice Johnson",
                Address = "123 Maple St",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 1,
                        CustomerId = 101,
                        TuberDriverId = 2,
                        OrderPlacedOnDate = DateTime.Now.AddHours(-6),
                        DeliveredOnDate = DateTime.Now.AddHours(-4),
                        Toppings = new List<Topping> { toppings[0], toppings[1] } 
                    }
                }
            },
            new Customer
            {
                Id = 102,
                Name = "Brian Smith",
                Address = "456 Oak Ave",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 2,
                        CustomerId = 102,
                        TuberDriverId = 4,
                        OrderPlacedOnDate = DateTime.Now.AddHours(-10),
                        DeliveredOnDate = DateTime.Now.AddHours(-8),
                        Toppings = new List<Topping> { toppings[3], toppings[4] } 
                    },
                    new TuberOrder
                    {
                        Id = 3,
                        CustomerId = 102,
                        TuberDriverId = 1,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-1),
                        DeliveredOnDate = DateTime.Now.AddDays(-1).AddHours(2),
                        Toppings = new List<Topping> { toppings[9] } 
                    }
                }
            },
            new Customer
            {
                Id = 103,
                Name = "Carla Nguyen",
                Address = "789 Pine Rd",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 4,
                        CustomerId = 103,
                        TuberDriverId = 3,
                        OrderPlacedOnDate = DateTime.Now.AddHours(-3),
                        DeliveredOnDate = DateTime.Now.AddHours(-1),
                        Toppings = new List<Topping> { toppings[2], toppings[3], toppings[6] } 
                    }
                }
            },
            new Customer
            {
                Id = 104,
                Name = "David Wilson",
                Address = "321 Birch Blvd",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 5,
                        CustomerId = 104,
                        TuberDriverId = 5,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                        DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(2),
                        Toppings = new List<Topping> { toppings[7], toppings[8] } 
                    }
                }
            },
            new Customer
            {
                Id = 105,
                Name = "Emma Davis",
                Address = "654 Cedar Ln",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 6,
                        CustomerId = 105,
                        TuberDriverId = 2,
                        OrderPlacedOnDate = DateTime.Now.AddHours(-12),
                        DeliveredOnDate = DateTime.Now.AddHours(-10),
                        Toppings = new List<Topping> { toppings[5], toppings[3] } 
                    }
                }
            },
            new Customer
            {
                Id = 106,
                Name = "Frank Miller",
                Address = "987 Elm St",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 7,
                        CustomerId = 106,
                        TuberDriverId = 1,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-1).AddHours(-6),
                        DeliveredOnDate = DateTime.Now.AddDays(-1).AddHours(-3),
                        Toppings = new List<Topping> { toppings[9], toppings[0] } 
                    }
                }
            },
            new Customer
            {
                Id = 107,
                Name = "Grace Lee",
                Address = "159 Walnut Dr",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 8,
                        CustomerId = 107,
                        TuberDriverId = 4,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-3),
                        DeliveredOnDate = DateTime.Now.AddDays(-3).AddHours(2),
                        Toppings = new List<Topping> { toppings[1], toppings[4], toppings[6] }
                    }
                }
            },
            new Customer
            {
                Id = 108,
                Name = "Henry Brown",
                Address = "753 Chestnut Ct",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 9,
                        CustomerId = 108,
                        TuberDriverId = 3,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-5),
                        DeliveredOnDate = DateTime.Now.AddDays(-5).AddHours(4),
                        Toppings = new List<Topping> { toppings[2], toppings[7] } 
                    }
                }
            },
            new Customer
            {
                Id = 109,
                Name = "Isabella Martinez",
                Address = "852 Willow Way",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 10,
                        CustomerId = 109,
                        TuberDriverId = 5,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-7),
                        DeliveredOnDate = DateTime.Now.AddDays(-7).AddHours(1),
                        Toppings = new List<Topping> { toppings[8], toppings[9] } 
                    }
                }
            },
            new Customer
            {
                Id = 110,
                Name = "Jack Thompson",
                Address = "951 Poplar Pl",
                TuberOrders = new List<TuberOrder>
                {
                    new TuberOrder
                    {
                        Id = 11,
                        CustomerId = 110,
                        TuberDriverId = 2,
                        OrderPlacedOnDate = DateTime.Now.AddDays(-2).AddHours(-4),
                        DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(-1),
                        Toppings = new List<Topping> { toppings[0], toppings[1], toppings[3] } 
                    }

                }
            } };




List<TuberTopping> tuberToppings = new List<TuberTopping>()
{

new TuberTopping { Id = 1, TuberOrderId = 1, ToppingId = 1 }, 
            new TuberTopping { Id = 2, TuberOrderId = 1, ToppingId = 2 }, 
            new TuberTopping { Id = 3, TuberOrderId = 1, ToppingId = 4 }, 

            new TuberTopping { Id = 4, TuberOrderId = 2, ToppingId = 3 }, 
            new TuberTopping { Id = 5, TuberOrderId = 2, ToppingId = 5 }, 

            new TuberTopping { Id = 6, TuberOrderId = 3, ToppingId = 10 }, 
            new TuberTopping { Id = 7, TuberOrderId = 4, ToppingId = 3 }, 
            new TuberTopping { Id = 8, TuberOrderId = 4, ToppingId = 4 }, 
            new TuberTopping { Id = 9, TuberOrderId = 4, ToppingId = 7 }, 
            new TuberTopping { Id = 10, TuberOrderId = 5, ToppingId = 8 }, 
            new TuberTopping { Id = 11, TuberOrderId = 5, ToppingId = 9 }, 

            new TuberTopping { Id = 12, TuberOrderId = 6, ToppingId = 6 }, 
            new TuberTopping { Id = 13, TuberOrderId = 6, ToppingId = 4 }, 

            new TuberTopping { Id = 14, TuberOrderId = 7, ToppingId = 10 }, 
            new TuberTopping { Id = 15, TuberOrderId = 7, ToppingId = 1 },  

            new TuberTopping { Id = 16, TuberOrderId = 8, ToppingId = 2 }, 
            new TuberTopping { Id = 17, TuberOrderId = 8, ToppingId = 5 }, 
            new TuberTopping { Id = 18, TuberOrderId = 8, ToppingId = 7 }, 
            new TuberTopping { Id = 19, TuberOrderId = 9, ToppingId = 3 }, 
            new TuberTopping { Id = 20, TuberOrderId = 9, ToppingId = 8 }, 

            new TuberTopping { Id = 21, TuberOrderId = 10, ToppingId = 9 }, 
            new TuberTopping { Id = 22, TuberOrderId = 10, ToppingId = 10 }, 

            new TuberTopping { Id = 23, TuberOrderId = 11, ToppingId = 1 }, 
            new TuberTopping { Id = 24, TuberOrderId = 11, ToppingId = 3 }, 
            new TuberTopping { Id = 25, TuberOrderId = 11, ToppingId = 4 }, 

            new TuberTopping { Id = 26, TuberOrderId = 12, ToppingId = 7 },
            
            new TuberTopping { Id = 27, TuberOrderId = 12, ToppingId = 5 } 

};

List<TuberDriver> drivers = new List<TuberDriver>()
{
new TuberDriver
            {
                Id = 1,
                Name = "Sam Wheeler",
                TuberDeliveries = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 3),
                    orders.First(o => o.Id == 7),
                    orders.First(o => o.Id == 12)
                }
            },
            new TuberDriver
            {
                Id = 2,
                Name = "Nina Lopez",
                TuberDeliveries = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 1),
                    orders.First(o => o.Id == 6),
                    orders.First(o => o.Id == 11)
                }
            },
            new TuberDriver
            {
                Id = 3,
                Name = "Marcus Green",
                TuberDeliveries = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 4),
                    orders.First(o => o.Id == 9)
                }
            },
            new TuberDriver
            {
                Id = 4,
                Name = "Olivia Chen",
                TuberDeliveries = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 2),
                    orders.First(o => o.Id == 8)
                }
            },
            new TuberDriver
            {
                Id = 5,
                Name = "Leo Carter",
                TuberDeliveries = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 5),
                    orders.First(o => o.Id == 10)
                }
            }

};

foreach (var order in orders)
{
    order.Toppings = tuberToppings
    .Where(tt => tt.TuberOrderId == order.Id) 
    .Select(tt => toppings.First(t => t.Id == tt.ToppingId))
    .ToList()!;

}

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();





// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

//add endpoints here



// Orders
app.MapGet("/tuberorders", () =>
{
    return orders;
});

app.MapGet("/tuberorders/{id}", (int id) =>
{
    var order = orders.FirstOrDefault(o => o.Id == id);
    if (order == null) return Results.NotFound();

    return Results.Ok(order);
});

app.MapPost("/tuberorders", (TuberOrder order) =>
{
    order.Id = orders.Max(o => o.Id) + 1;
    order.OrderPlacedOnDate = DateTime.Now;
    order.Toppings ??= new List<Topping>();
    orders.Add(order);
    return Results.Created($"/tuberorders/{order.Id}", order);
});

app.MapPut("/tuberorders/{id}", (int id, TuberOrder updatedOrder) =>
{
    var order = orders.FirstOrDefault(o => o.Id == id);
    if (order == null) return Results.NotFound();

    order.CustomerId = updatedOrder.CustomerId;
    order.TuberDriverId = updatedOrder.TuberDriverId;
    order.OrderPlacedOnDate = updatedOrder.OrderPlacedOnDate;
    order.DeliveredOnDate = updatedOrder.DeliveredOnDate;
    order.Toppings = updatedOrder.Toppings ?? new List<Topping>();

    return Results.Ok(order);
});

app.MapPost("/tuberorders/{id}/complete", (int id) =>
{
    var order = orders.FirstOrDefault(o => o.Id == id);
    if (order == null) return Results.NotFound();

    order.DeliveredOnDate = DateTime.Now;
    return Results.Ok(order);
});

// Toppings
app.MapGet("/toppings", () =>
{
    return Results.Ok(toppings);
});

app.MapGet("/toppings/{id}", (int id) =>
{
    var topping = toppings.FirstOrDefault(t => t.Id == id);
    if (topping == null) return Results.NotFound();
    return Results.Ok(topping);
});

// TuberToppings
app.MapGet("/tubertoppings", () =>
{
    return Results.Ok(tuberToppings);
});
app.MapGet("/tubertoppings/{id}", (int id) =>
{
    TuberTopping orderToppings = tuberToppings.FirstOrDefault(tt => tt.Id == id);
    return Results.Ok(orderToppings);
});

app.MapPost("/tubertoppings", (TuberTopping tt) =>
{
    tt.Id = (tuberToppings.Max(t => (int?)t.Id) ?? 0) + 1;
    tuberToppings.Add(tt);

   
    var order = orders.FirstOrDefault(o => o.Id == tt.TuberOrderId);
    var topping = toppings.FirstOrDefault(t => t.Id == tt.ToppingId);
    if (order != null && topping != null)
    {
        order.Toppings.Add(topping);
    }

    return Results.Created($"/tubertoppings/{tt.Id}", tt);
});

app.MapDelete("/tubertoppings/{id}", (int id) =>
{
    var tt = tuberToppings.FirstOrDefault(t => t.Id == id);
    if (tt == null) return Results.NotFound();

   
    var order = orders.FirstOrDefault(o => o.Id == tt.TuberOrderId);
    var topping = toppings.FirstOrDefault(t => t.Id == tt.ToppingId);
    if (order != null && topping != null)
    {
        order.Toppings.Remove(topping);
    }

    tuberToppings.Remove(tt);
    return Results.Ok(tt);
});


// Customers
app.MapGet("/customers", () =>
{
    foreach (var customer in customers)
        customer.TuberOrders ??= new List<TuberOrder>();
    return Results.Ok(customers);
});

app.MapGet("/customers/{id}", (int id) =>
{
    Customer customer = customers.FirstOrDefault(c => c.Id == id);
    List<TuberOrder> customerOrder = orders.Where(o => o.CustomerId == id).ToList();
    return Results.Ok(new CustomerDTO
    {
        Name = customer.Name,
        Address = customer.Address,
        TuberOrders = customerOrder.Select(c => new OrderDTO
        {
            Id = c.Id,
            CustomerId = c.CustomerId,
            TuberDriverId = c.TuberDriverId,
            OrderPlacedOnDate = c.OrderPlacedOnDate,
            DeliveredOnDate = c.DeliveredOnDate,
            Toppings = c.Toppings
        }).ToList()
    });
}); 

app.MapPost("/customers", (Customer customer) =>
{
    customer.Id = customers.Max(c => c.Id) + 1;
    customer.TuberOrders ??= new List<TuberOrder>();
    customers.Add(customer);
    return Results.Created($"/customers/{customer.Id}", customer);
});


app.MapDelete("/customers/{id}", (int id) =>
{
    var customer = customers.FirstOrDefault(c => c.Id == id);
    if (customer != null) customers.Remove(customer);
    return Results.Ok(customer);
});

// Drivers
app.MapGet("/tuberdrivers", () =>
{
    return Results.Ok(drivers);
     
});

app.MapGet("/tuberdrivers/{id}", (int id) =>
{
    var driver = drivers.FirstOrDefault(d => d.Id == id);
    if (driver == null) return Results.NotFound();

    var dto = new DriverDTO
    {
        Id = driver.Id,
        Name = driver.Name,
        TuberDeliveries = orders
            .Where(o => o.TuberDriverId == driver.Id)
            .Select(o => new OrderDTO
            {
                Id = o.Id,
                CustomerId = o.CustomerId,
                TuberDriverId = o.TuberDriverId,
                OrderPlacedOnDate = o.OrderPlacedOnDate,
                DeliveredOnDate = o.DeliveredOnDate,
                Toppings = o.Toppings.ToList() ?? new List<Topping>()
            }).ToList()
    };

    return Results.Ok(dto);
});



app.Run();
//don't touch or move this!
public partial class Program { }
