namespace HospitalManagement.Domain.Entities
{
    public sealed class Role
    {
        public short Id { get;}
        public string? Name { get; private set; }
        
        public ICollection<User>? Users { get; private set; }


        private Role() { }
        private Role(string name)
        {
            Name = name;
        }

        public static Role Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Role name cannot be null or empty.");
            
            return new Role(name);
        }
    }
}
