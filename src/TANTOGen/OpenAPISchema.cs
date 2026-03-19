using System.Collections.Generic;

namespace TANTOGen;

public class OpenAPISchema
{
    public string OpenAPI { get; set; }
    public OpenAPIInfo Info { get; set; }
    public List<OpenAPIServer> Servers { get; set; }
    public Dictionary<string, OpenAPIPathItem> Paths { get; set; }
    public OpenAPIComponents Components { get; set; }
    public List<OpenAPITag> Tags { get; set; }

    public static OpenAPISchema FromJson(string json)
    {
        return JsonDeserializer.Deserialize<OpenAPISchema>(json);
    }
}

public class OpenAPIInfo
{
    public string Title { get; set; }
    public string Version { get; set; }
    public string Description { get; set; }
    public string TermsOfService { get; set; }
    public OpenAPIContact Contact { get; set; }
    public OpenAPILicense License { get; set; }
}

public class OpenAPIContact
{
    public string Name { get; set; }
    public string Url { get; set; }
    public string Email { get; set; }
}

public class OpenAPILicense
{
    public string Name { get; set; }
    public string Url { get; set; }
}

public class OpenAPIServer
{
    public string Url { get; set; }
    public string Description { get; set; }
    public Dictionary<string, OpenAPIServerVariable> Variables { get; set; }
}

public class OpenAPIServerVariable
{
    public List<string> Enum { get; set; }
    public string Default { get; set; }
    public string Description { get; set; }
}

public class OpenAPIPathItem
{
    public string Summary { get; set; }
    public string Description { get; set; }
    public OpenAPIOperation Get { get; set; }
    public OpenAPIOperation Post { get; set; }
    public OpenAPIOperation Put { get; set; }
    public OpenAPIOperation Delete { get; set; }
    public OpenAPIOperation Patch { get; set; }
    public OpenAPIOperation Head { get; set; }
    public OpenAPIOperation Options { get; set; }
    public OpenAPIOperation Trace { get; set; }
    public List<OpenAPIParameter> Parameters { get; set; }
}

public class OpenAPIOperation
{
    public List<string> Tags { get; set; }
    public string Summary { get; set; }
    public string Description { get; set; }
    public string OperationId { get; set; }
    public List<OpenAPIParameter> Parameters { get; set; }
    public OpenAPIRequestBody RequestBody { get; set; }
    public Dictionary<string, OpenAPIResponse> Responses { get; set; }
    public bool Deprecated { get; set; }
    public List<Dictionary<string, List<string>>> Security { get; set; }
}

public class OpenAPIParameter
{
    public string Name { get; set; }
    public string In { get; set; }
    public string Description { get; set; }
    public bool Required { get; set; }
    public bool Deprecated { get; set; }
    public bool AllowEmptyValue { get; set; }
    public string Style { get; set; }
    public bool Explode { get; set; }
    public bool AllowReserved { get; set; }
    public OpenAPISchemaObject Schema { get; set; }
    public object Example { get; set; }
    public Dictionary<string, OpenAPIExample> Examples { get; set; }
}

public class OpenAPIRequestBody
{
    public string Description { get; set; }
    public Dictionary<string, OpenAPIMediaType> Content { get; set; }
    public bool Required { get; set; }
}

public class OpenAPIMediaType
{
    public OpenAPISchemaObject Schema { get; set; }
    public object Example { get; set; }
    public Dictionary<string, OpenAPIExample> Examples { get; set; }
    public Dictionary<string, OpenAPIEncoding> Encoding { get; set; }
}

public class OpenAPIEncoding
{
    public string ContentType { get; set; }
    public Dictionary<string, OpenAPIHeader> Headers { get; set; }
    public string Style { get; set; }
    public bool Explode { get; set; }
    public bool AllowReserved { get; set; }
}

public class OpenAPIHeader
{
    public string Description { get; set; }
    public bool Required { get; set; }
    public bool Deprecated { get; set; }
    public bool AllowEmptyValue { get; set; }
    public OpenAPISchemaObject Schema { get; set; }
}

public class OpenAPIResponse
{
    public string Description { get; set; }
    public Dictionary<string, OpenAPIHeader> Headers { get; set; }
    public Dictionary<string, OpenAPIMediaType> Content { get; set; }
    public Dictionary<string, OpenAPILink> Links { get; set; }
}

public class OpenAPILink
{
    public string OperationRef { get; set; }
    public string OperationId { get; set; }
    public Dictionary<string, object> Parameters { get; set; }
    public object RequestBody { get; set; }
    public string Description { get; set; }
}

public class OpenAPIExample
{
    public string Summary { get; set; }
    public string Description { get; set; }
    public object Value { get; set; }
    public string ExternalValue { get; set; }
}

public class OpenAPISchemaObject
{
    public string Type { get; set; }
    public string Format { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public object Default { get; set; }
    public bool Nullable { get; set; }
    public bool ReadOnly { get; set; }
    public bool WriteOnly { get; set; }
    public bool Deprecated { get; set; }

    // Validation
    public double? Minimum { get; set; }
    public double? Maximum { get; set; }
    public double? ExclusiveMinimum { get; set; }
    public double? ExclusiveMaximum { get; set; }
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }
    public string Pattern { get; set; }
    public int? MinItems { get; set; }
    public int? MaxItems { get; set; }
    public bool UniqueItems { get; set; }
    public int? MinProperties { get; set; }
    public int? MaxProperties { get; set; }
    public double? MultipleOf { get; set; }

    // Object properties
    public Dictionary<string, OpenAPISchemaObject> Properties { get; set; }
    public List<string> Required { get; set; }
    public object AdditionalProperties { get; set; }

    // Array items
    public OpenAPISchemaObject Items { get; set; }

    // Enum
    public List<object> Enum { get; set; }

    // Composition
    public List<OpenAPISchemaObject> AllOf { get; set; }
    public List<OpenAPISchemaObject> OneOf { get; set; }
    public List<OpenAPISchemaObject> AnyOf { get; set; }
    public OpenAPISchemaObject Not { get; set; }

    // Reference
    public string Ref { get; set; }

    // External documentation
    public OpenAPIExternalDocumentation ExternalDocs { get; set; }

    // Example
    public object Example { get; set; }

    // Discriminator
    public OpenAPIDiscriminator Discriminator { get; set; }

    // XML
    public OpenAPIXml Xml { get; set; }
}

public class OpenAPIDiscriminator
{
    public string PropertyName { get; set; }
    public Dictionary<string, string> Mapping { get; set; }
}

public class OpenAPIXml
{
    public string Name { get; set; }
    public string Namespace { get; set; }
    public string Prefix { get; set; }
    public bool Attribute { get; set; }
    public bool Wrapped { get; set; }
}

public class OpenAPIComponents
{
    public Dictionary<string, OpenAPISchemaObject> Schemas { get; set; }
    public Dictionary<string, OpenAPIResponse> Responses { get; set; }
    public Dictionary<string, OpenAPIParameter> Parameters { get; set; }
    public Dictionary<string, OpenAPIExample> Examples { get; set; }
    public Dictionary<string, OpenAPIRequestBody> RequestBodies { get; set; }
    public Dictionary<string, OpenAPIHeader> Headers { get; set; }
    public Dictionary<string, OpenAPISecurityScheme> SecuritySchemes { get; set; }
    public Dictionary<string, OpenAPILink> Links { get; set; }
    public Dictionary<string, OpenAPICallback> Callbacks { get; set; }
}

public class OpenAPISecurityScheme
{
    public string Type { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string In { get; set; }
    public string Scheme { get; set; }
    public string BearerFormat { get; set; }
    public OpenAPIOAuthFlows Flows { get; set; }
    public string OpenIdConnectUrl { get; set; }
}

public class OpenAPIOAuthFlows
{
    public OpenAPIOAuthFlow Implicit { get; set; }
    public OpenAPIOAuthFlow Password { get; set; }
    public OpenAPIOAuthFlow ClientCredentials { get; set; }
    public OpenAPIOAuthFlow AuthorizationCode { get; set; }
}

public class OpenAPIOAuthFlow
{
    public string AuthorizationUrl { get; set; }
    public string TokenUrl { get; set; }
    public string RefreshUrl { get; set; }
    public Dictionary<string, string> Scopes { get; set; }
}

public class OpenAPICallback
{
    public Dictionary<string, OpenAPIPathItem> Expressions { get; set; }
}

public class OpenAPITag
{
    public string Name { get; set; }
    public string Description { get; set; }
    public OpenAPIExternalDocumentation ExternalDocs { get; set; }
}

public class OpenAPIExternalDocumentation
{
    public string Description { get; set; }
    public string Url { get; set; }
}
