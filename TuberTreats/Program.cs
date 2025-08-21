using TuberTreats.Models;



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
                // Toppings = new List<Topping>
                // {
                //     toppings[0],
                //     toppings[1],
                //     toppings[3]
                // }
            },
            new TuberOrder
            {
                Id = 2,
                CustomerId = 10,
                TuberDriverId = 4,
                OrderPlacedOnDate = DateTime.Now.AddHours(-8),
                DeliveredOnDate = DateTime.Now.AddHours(-6),
                // Toppings = new List<Topping>
                // {
                //     toppings[2],
                //     toppings[4]
                // }
            },
            new TuberOrder
            {
                Id = 3,
                CustomerId = 3,
                TuberDriverId = 1,
                OrderPlacedOnDate = DateTime.Now.AddDays(-1),
                DeliveredOnDate = DateTime.Now.AddDays(-1).AddHours(2),
                // Toppings = new List<Topping>
                // {
                //     toppings[5],
                //     toppings[3],
                //     toppings[6]
                // }
            },
            new TuberOrder
            {
                Id = 4,
                CustomerId = 4,
                TuberDriverId = 3,
                OrderPlacedOnDate = DateTime.Now.AddHours(-2),
                DeliveredOnDate = DateTime.Now,
                // Toppings = new List<Topping>
                // {
                //     toppings[7],
                //     toppings[8]
                // }
            },

new TuberOrder
            {
                Id = 5,
                CustomerId = 5,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[9],
                //     toppings[0],
                //     toppings[1]
                // }
            },
            new TuberOrder
            {
                Id = 6,
                CustomerId = 3,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[2],
                //     toppings[0],
                //     toppings[1]
                // }
            },
            new TuberOrder
            {
                Id = 7,
                CustomerId = 2,
                TuberDriverId = 3,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[9],
                //     toppings[5],
                //     toppings[1]
                // }
            },
            new TuberOrder
            {
                Id = 8,
                CustomerId = 6,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[9],
                //     toppings[0],
                //     toppings[2]
                // }
            },
                  new TuberOrder
            {
                Id = 9,
                CustomerId = 1,
                TuberDriverId = 1,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[8],
                //     toppings[0],
                //     toppings[2]
                // }
            },
                  new TuberOrder
            {
                Id = 10,
                CustomerId = 2,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[9],
                //     toppings[1],
                //     toppings[2]
                // }
            },
                  new TuberOrder
            {
                Id = 11,
                CustomerId = 6,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[9],
                //     toppings[0],
                //     toppings[2]
                // }
            },
                  new TuberOrder
            {
                Id = 12,
                CustomerId = 6,
                TuberDriverId = 5,
                OrderPlacedOnDate = DateTime.Now.AddDays(-2),
                DeliveredOnDate = DateTime.Now.AddDays(-2).AddHours(3),
                // Toppings = new List<Topping>
                // {
                //     toppings[9],
                //     toppings[0],
                //     toppings[2]
                // }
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
                TuberOrders = new List<TuberOrder>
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
                TuberOrders = new List<TuberOrder>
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
                TuberOrders = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 4),
                    orders.First(o => o.Id == 9)
                }
            },
            new TuberDriver
            {
                Id = 4,
                Name = "Olivia Chen",
                TuberOrders = new List<TuberOrder>
                {
                    orders.First(o => o.Id == 2),
                    orders.First(o => o.Id == 8)
                }
            },
            new TuberDriver
            {
                Id = 5,
                Name = "Leo Carter",
                TuberOrders = new List<TuberOrder>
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
        .ToList();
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


//orders
app.MapGet("/orders", () =>
{
    return orders;

});

app.MapGet("/orders/{id}", (int id) =>
{
    return orders.Where(o => o.Id == id);
});

app.MapPost("/newOrder", (TuberOrder order) =>
{
    order.Id = orders.Max(o => o.Id) + 1;
    orders.Add(order);
    return Results.Created($"/newOrder/{order.Id}", new TuberOrder
    {
        Id = order.Id,
        OrderPlacedOnDate = DateTime.Today,
        CustomerId = order.CustomerId,
        TuberDriverId = order.TuberDriverId,
        DeliveredOnDate = DateTime.Today,
        Toppings = order.Toppings
    });
});

app.MapPut("/orderdriver/{id}", (int id, TuberOrder newDriver) =>
{
    TuberOrder orderToUpdate = orders.FirstOrDefault(o => o.Id == id);

    orderToUpdate.Id = newDriver.Id;
    orderToUpdate.OrderPlacedOnDate = newDriver.OrderPlacedOnDate;
    orderToUpdate.CustomerId = newDriver.CustomerId;
    orderToUpdate.TuberDriverId = newDriver.TuberDriverId;
    orderToUpdate.DeliveredOnDate = newDriver.DeliveredOnDate;
    orderToUpdate.Toppings = newDriver.Toppings;

});

app.MapPost("/ordercomplete/{id}", (int id) =>
{
    TuberOrder orderToComplete = orders.FirstOrDefault(o => o.Id == id);
    orderToComplete.DeliveredOnDate = DateTime.Today;
});



//toppings
app.MapGet("/toppings", () =>
{
    return toppings;
});
app.MapGet("/toppings/{id}", (int id) =>
{
   return toppings.Where(t => t.Id == id);
});


//tubertoppings
app.MapGet("/tubertoppings", () =>
{
    return tuberToppings;
});

app.MapPost("/tubertopping/", (TuberTopping topping) =>
{

    topping.Id = tuberToppings.Max(t => t.Id) + 1;
    tuberToppings.Add(topping);
    return Results.Created($"/tubertopping/{topping.Id}", new TuberTopping
    {
        Id = topping.Id,
        TuberOrderId = topping.TuberOrderId,
        ToppingId = topping.ToppingId
    });
});

app.MapDelete("/orders/{orderId}/topping/{toppingId}", (int orderId, int toppingId) =>
{
    var order = orders.FirstOrDefault(o => o.Id == orderId);
    var topping = toppings.FirstOrDefault(t => t.Id == toppingId);

    order.Toppings.Remove(topping);

  
var tuberToppingLink = tuberToppings.FirstOrDefault(tt => tt.TuberOrderId == orderId && tt.ToppingId == toppingId);
    if (tuberToppingLink != null)
    {
        tuberToppings.Remove(tuberToppingLink);
    }

    return Results.Ok(order);

});




//customers
app.MapGet("/customers", () =>
{
    return customers;
});

app.MapGet("/customers/{id}", (int id) =>
{
    return customers.Where(c => c.Id == id);
});

app.MapPost("/newcustomer", (Customer newCustomer) =>
{
    newCustomer.Id = customers.Max(m => m.Id) + 1;
    return Results.Created($"/newCustomer/{newCustomer.Id}", new Customer
    {
        Name = newCustomer.Name,
        Address = newCustomer.Address,
        TuberOrders = newCustomer.TuberOrders,
    });
});

app.MapDelete("/rmvCustomer", (int id) =>
{
    var customer = customers.FirstOrDefault(c => c.Id == id);
    customers.Remove(customer);

});

//drivers
app.MapGet("/tuberdrivers", () =>
{
    return drivers;
});


app.MapGet("/tuberdrivers/{id}", (int id) =>
{
    return drivers.Where(d => d.Id == id);
});

app.Run();
//don't touch or move this!
public partial class Program { }
