Language Integrated Query (LINQ) is the name for a set of technologies
based on the integration of query capaabilities directly into the C# language. 
Instead of doing query operations with languages and data sources from SQL, you can 
directly do it in C#. 


* Query Expressions examine and transform data from any LINQ-enabled data source. 
   for example, a single query can retrieve data from a SQL database and produce an 
   XML stream as output. 

* Query expressions use many familiar C# language constructs, which make them easy to read. 

* The variables in a query expression are all strongly typed. 

* A query is NOT executed until you iterate over the query variable, for example in a foreach statement. 




in-memory data: if the data is of a type that implements IEnumerable<T>, then query
the data by using LINQ to objects.


Remote Data: use --> IQueryable<T> interface. 



A query is an expression that retrieves data from a data source. Different
data sources have different native query languages, for example SQL for relational databases and
XQuery for XML. Devs must learn a new query language for each type of data source or data format that they 
must support. LINQ simplifies this situation by offering a consistent C# language model for kinds of data sources and
formats. In a LINQ query you ALWAYS work with C# objects. You use the same basic coding patterns to query and 
transform data in XML documents, SQL databases, .NET collections, and any other format when a LINQ provider is available.  


All LINQ query operations consist of three distinct actions: 

1. Obtain the data source.
2. Create the query
3. Execute the query.