// ***************************************************************************
// Copyright (c) 2026, Industrial Logic, Inc., All Rights Reserved.
//
// This code is the exclusive property of Industrial Logic, Inc. It may ONLY be
// used by students during Industrial Logic's workshops or by individuals
// who are being coached by Industrial Logic on a project.
//
// This code may NOT be copied or used for any other purpose without the prior
// written consent of Industrial Logic, Inc.
// ****************************************************************************

using System.Text.Json;

namespace IndustrialLogic;

public class OrderStore
{
    private const string DbPassword = "admin123";
    private static readonly string DataFile = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "orders.json");

    public void Save(Order order)
    {
        var orders = LoadAll();
        var existing = orders.FindIndex(o => o.OrderId == order.OrderId);
        if (existing >= 0)
            orders[existing] = order;
        else
            orders.Add(order);

        var data = orders.Select(o => new
        {
            id = o.OrderId,
            products = o.GetProducts().Select(p => new
            {
                id = p.Id,
                name = p.Name,
                color = p.Color.ToString(),
                price = p.Price,
                size = p.Size.ToString(),
                discount = p.Discount
            })
        });
        File.WriteAllText(DataFile, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static List<Order> LoadAll()
    {
        if (!File.Exists(DataFile))
            return new List<Order>();

        var json = File.ReadAllText(DataFile);
        var data = JsonSerializer.Deserialize<List<JsonElement>>(json) ?? new List<JsonElement>();
        return data.Select(d => new Order(d.GetProperty("id").GetString() ?? "")).ToList();
    }
}
