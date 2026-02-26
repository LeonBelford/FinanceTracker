namespace FinanceService.Models
{
    public class UserData
    {

        public int Id { get; set; }

        private static int _id;
        public int InternalUserId { get { return _InternalUserId; } private set { _InternalUserId = value; } }
        private int _InternalUserId;
        private static int _InitInternalUserId;

        public string UserName { get { return _UserName;} private set { _UserName = value; } }
        private string _UserName = string.Empty;
        public DateTime CreationDate { get{return _CreationDate;} private set{ _CreationDate = value; } }
        private DateTime _CreationDate;


        // initializes the ID for the User
        // TODO: add a call to the soon integrated DB to find the current highest ID for both and start from there
        static UserData()
        {
            Random random = new Random();
            _InitInternalUserId = random.Next(1000, 2000);
            _id = 0;
        }
        public UserData(string? UserName)
        {
            this.Id = _id + 1;
            this.InternalUserId = _InitInternalUserId + 1;
            //check if the UserName String is valid
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrWhiteSpace(UserName))
                this.UserName = "NewUser #" + this.InternalUserId;
            else
                this.UserName = $"{UserName} #" + this.InternalUserId;

            this.CreationDate = DateTime.Now.Date;
        }
    }

}