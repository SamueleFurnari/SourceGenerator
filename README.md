# Overview

This project implements a source code generator that generates code to register transient services in the CI container from classes marked with the `[EndpointAttribute]` attribute.

# Usage

To use the generator, first add a reference to `EndpointSourceGenerator` project and make sure to specify `OutputItemType="Analyzer" ReferenceOutputAssembly="false"` in the reference statement.

Then, take a look at the sample code in `EndpointSourceGeneratorSample` to see how to use the generator.

Simply put, you need to:
- Define the `EndpointAttribute` attribute class
- Define the `IEndpoint` interface
- Define a class that implements the `IEndpoint` interface and mark it with the `Endpoint` attribute. 
- In the startup code, add `builder.Services.AddGeneratedEndpoints();` to invoke the automatically generated code.

Next improvement: Make the automatically generated class namespace configurable