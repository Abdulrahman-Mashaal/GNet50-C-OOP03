namespace Session03.Practical
{
    // Completed shipment: the delivery is finished, so this type is final.
    // sealed class -> it can inherit from Shipment, but no class can inherit from it:
    // class ArchivedShipment : CompletedShipment { }   // compile error CS0509
    public sealed class CompletedShipment : Shipment
    {
        #region Constructors

        // Constructor chaining: passes all inherited members to the Shipment constructor
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        #endregion

        #region Properties

        protected override string ShipmentType
        {
            get { return "Completed Shipment"; }
        }

        #endregion

        #region Methods

        // No extra fields, so the base version already prints everything needed
        public override void PrintShipment()
        {
            base.PrintShipment();
        }

        #endregion
    }
}
