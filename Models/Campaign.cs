namespace BloodConnectJordan.Models
{
    public sealed class Campaign
    {
        public int CampaignId { get; set; }
        public string CampaignName { get; private set; }
        public DateTime CampaignDate { get; private set; }//0001-01-01 00:00:00.0000000
        public string Description { get; private set; }
        public string City { get; private set; }
        public string CenterName { get; private set; }
        public string[] RequiredBloodTypes { get; private set; }//["A+","B+"]

        public Campaign(string campaignName, string description, DateTime campaignDate, string city, string centerName, string[] requiredBloodTypes)
        {
            CampaignName = ValidateString(campaignName, nameof(campaignName));
            Description = ValidateString(description, nameof(description));
            CampaignDate = ValidateDate(campaignDate);
            City = ValidateString(city, nameof(city));
            CenterName = ValidateString(centerName, nameof(centerName));
            RequiredBloodTypes = ValidateBloodTypes(requiredBloodTypes);
        }

        public void UpdateName(string newName) => CampaignName = ValidateString(newName, nameof(newName));

        public void UpdateDescription(string newDescription) => Description = ValidateString(newDescription, nameof(newDescription));

        public void UpdateDate(DateTime newDate) => CampaignDate = ValidateDate(newDate);

        public void UpdateCity(string newCity) => City = ValidateString(newCity, nameof(newCity));

        public void UpdateCenterName(string newCenterName) => CenterName = ValidateString(newCenterName, nameof(newCenterName));

        public void UpdateRequiredBloodTypes(string[] newBloodTypes) => RequiredBloodTypes = ValidateBloodTypes(newBloodTypes);

        private static string ValidateString(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{paramName} cannot be empty.", paramName);

            return value.Trim();
        }

        private static DateTime ValidateDate(DateTime date)
        {//0001-01-01 00:00:00.0000000
            if (date == default(DateTime) || date == DateTime.MinValue)
                throw new ArgumentException("Campaign date is required and must be a valid date.");

            return date;
        }

        private static string[] ValidateBloodTypes(string[] bloodTypes)
        {
            if (bloodTypes == null || bloodTypes.Length == 0)
                throw new ArgumentException("Required blood types cannot be null or empty.",
            nameof(bloodTypes));
            for (int i = 0; i < bloodTypes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(bloodTypes[i]))
                    throw new ArgumentException("Blood type entries cannot be empty.",
                nameof(bloodTypes));
                bloodTypes[i] = bloodTypes[i].Trim().ToUpperInvariant();
            }
            return bloodTypes;
        }
    }
}

