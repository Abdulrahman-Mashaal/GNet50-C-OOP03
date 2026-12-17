namespace Session03.Practical
{
    public class Shipment
    {
        #region Private Fields
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;
        #endregion

        #region Constructors

        // Constructor 1: tracking code only, everything else gets default values
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Constructor 2: all data
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            // Start from valid defaults, so if an argument is invalid
            // the setter keeps this default and the object stays valid
            _trackingCode = "N/A";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            // Assign through the properties so the validation rules apply
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        #endregion

        #region Properties

        // Read-only from outside: public getter, private setter with validation
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
                // invalid -> keep previous valid value
            }
        }

        // Read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Read/write with validation
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Composition: every shipment owns exactly one DeliveryAddress.
        // DeliveryAddress is a struct, so its value is stored inside the shipment itself:
        // it is never shared with another shipment and it is destroyed with its shipment
        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        // Calculated on request, not stored in a field.
        // virtual -> child classes can override it to add their own fees
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Title printed above the shipment details; each child class overrides it
        protected virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        #endregion

        #region Methods

        // Updates the fee only when newFee > 0
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Method overloading: same name, different parameter lists.
        // The compiler picks the version from the arguments (static binding)

        // Version 1: updates the weight only when newWeight > 0
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        // Version 2: updates the weight to newWeight plus the extra packing weight.
        // Both values must be valid, otherwise the previous weight is kept
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                UpdateWeight(newWeight + extraPackingWeight);
        }

        // Prints all shipment information including the estimated cost.
        // virtual -> child classes can override it to print their own details
        public virtual void PrintShipment()
        {
            PrintBaseDetails();
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        // Title + the fields shared by every shipment type.
        // protected -> the child overrides reuse it instead of repeating these lines
        protected void PrintBaseDetails()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
        }

        #endregion
    }
}
