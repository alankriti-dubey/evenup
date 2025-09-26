namespace EvenUp.Api.Models{
    public class Debt{
        public Guid Id {get; set;}
        public Guid FromUserId {get; set;}
        public Guid ToUserId {get; set;}
        public decimal Amount {get; set;}
        public Guid SplitId {get; set;}
        public bool isSettled {get; set;}
    }
}