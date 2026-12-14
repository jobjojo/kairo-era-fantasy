using UnityEngine.Purchasing.GoogleBilling.Interfaces;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing.GoogleBilling.Models;

internal abstract class BillingClientBase : IBillingClientBase
{
	protected string m_ObfuscatedAccountId;

	protected string m_ObfuscatedProfileId;

	private static AndroidJavaClass s_BillingClientClass;

	public AndroidJavaObject m_BillingClient { get; protected set; }

	public void StartConnection(IBillingClientStateListener billingClientStateListener)
	{
	}

	public GoogleBillingConnectionState GetConnectionState()
	{
		return GoogleBillingConnectionState.Disconnected;
	}

	internal static AndroidJavaClass GetBillingClientClass()
	{
		return null;
	}
}
