namespace ITIExamSystem.Abstractions
{
    public class PaginatedList<T>(List<T>items , int pageNumber , int countOfDatabaseRecords , int numberOfRecordsOnThePage)
    {
        public List<T> Items { get; private set; } = items;

        public int PageNumber { get; private set; } = pageNumber;

        public int TotalPages { get; private set; } = (int)Math.Ceiling(countOfDatabaseRecords / (double)numberOfRecordsOnThePage);

        public bool HasPreviousPage => PageNumber > 1;

        public bool HasNextPage => PageNumber < TotalPages; 


        public static async Task<PaginatedList<T>>CreateAsync(IQueryable<T> source , int pageNumber , int pageSize , CancellationToken cancellationToken = default) 
        {  //IQueryable means we`re not yet in the database , we just describe the query


            int countOfDatabaseRecords = await source.CountAsync(cancellationToken);
            //here is CountAsync made the query (SELECT COUNT(*) FROM ..) run on SQL and Retured an integer

            var items = await source.Skip((pageNumber -1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginatedList<T>(items, pageNumber, countOfDatabaseRecords, pageSize);
        }
    }
}
