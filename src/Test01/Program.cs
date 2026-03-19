

using Microsoft.EntityFrameworkCore;
using TANTODDD;
using TANTODTO;

//var options = new DbContextOptionsBuilder<PersonAggregateRoot>().UseInMemoryDatabase("PersonDatabase").Options;
//var context = new PersonAggregateRoot(options);
//var personMarioRossiId = context.SetPerson("Mario", "Rossi");
//var personLuigiBianchiId = context.SetPerson("Luigi", "Bianchi");
//var personMarioRossi = context.Find("Mario Rossi");


//var v1Json = File.ReadAllText("v1.json");
//var v1Schema = JsonDeserializer.Deserialize<OpenAPISchema>(v1Json);

//// Debug: Check if schema is correctly deserialized
//Console.WriteLine($"Schema loaded: {v1Schema?.Info?.Title}");
//Console.WriteLine($"Paths count: {v1Schema?.Paths?.Count}");
//Console.WriteLine($"Components schemas count: {v1Schema?.Components?.Schemas?.Count}");

//if (v1Schema?.Paths != null)
//{
//    foreach (var path in v1Schema.Paths)
//    {
//        Console.WriteLine($"Path: {path.Key}");
//        if (path.Value.Post?.RequestBody?.Content != null)
//        {
//            var content = path.Value.Post.RequestBody.Content.FirstOrDefault();
//            var schema = content.Value?.Schema;
//            Console.WriteLine($"  RequestBody Schema Ref: {schema?.Ref ?? "null"}");
//            Console.WriteLine($"  RequestBody Schema Type: {schema?.Type ?? "null"}");
//        }
//    }
//}

//var code = ProxyGen.GenerateProxyCode(v1Schema, "CIAO");
//Console.WriteLine("Generated Code:");
//Console.WriteLine(code);


///
/// Extension Members
/// 
///
/// DDD
/// 
///
/// CODE GENERATION
/// 
var client = new PersonClient();
await client.CreatePerson(new PersonCreateRequest
{

    FirstName = "Mario",
    LastName = "Rossi"

});
await client.CreatePerson(new PersonCreateRequest
{

    FirstName = "Luigi",
    LastName = "Bianchi"

});

var result = await client.GetPersonByFullName("Luigi Bianchi");

///
/// VALUE TYPES
/// 

PhysicsValue<decimal> v = (42, PhysicsUM.Volt);
PhysicsValue<decimal> i = (33, PhysicsUM.Ampere);
var p = v * i;


///
///
///
Console.ReadLine();
