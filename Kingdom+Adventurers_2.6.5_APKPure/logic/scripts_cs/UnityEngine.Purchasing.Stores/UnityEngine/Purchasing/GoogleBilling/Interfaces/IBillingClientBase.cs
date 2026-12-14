using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing.GoogleBilling.Interfaces;

internal interface IBillingClientBase
{
	void StartConnection(IBillingClientStateListener billingClientStateListener);

	GoogleBillingConnectionState GetConnectionState();
}
