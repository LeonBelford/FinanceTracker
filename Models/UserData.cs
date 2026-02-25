namespace FinanceService.Models
{
    public class UserData
    {

        public int Id { get; set; }
        private static int _id;
        public int InternalUserId { get; private set; }
        private static int _InternalUserId;
        public string UserName { get; private set; } = string.Empty;
        public DateTime CreationDate { get; private set; }


        // initializes the ID for the User
        // TODO: add a call to the soon integrated DB to find the current highest ID for both and start from there
        static UserData()
        {
            Random random = new Random();
            _InternalUserId = random.Next(1000, 2000);
            _id = 0;
        }
        public UserData(string? UserName)
        {
            this.Id = _id + 1;
            this.InternalUserId = _InternalUserId + 1;
            //check if the UserName String is valid
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrWhiteSpace(UserName))
                this.UserName = "NewUser #" + this.InternalUserId;
            else
                this.UserName = $"{UserName} #" + this.InternalUserId;

            this.CreationDate = DateTime.Now.Date; 
        }
    }

}