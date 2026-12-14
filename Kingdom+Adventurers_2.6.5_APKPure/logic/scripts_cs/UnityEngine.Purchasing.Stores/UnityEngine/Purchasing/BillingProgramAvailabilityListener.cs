using System;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class BillingProgramAvailabilityListener : AndroidJavaProxy
{
	private const string k_AndroidBillingProgramAvailabilityListenerClassName = "com.android.billingclient.api.BillingProgramAvailabilityListener";

	private readonly Action<IGoogleBillingResult> m_OnBillingProgramAvailabilityResponseAction;

	internal BillingProgramAvailabilityListener(Action<IGoogleBillingResult> onBillingProgramAvailabilityResponseAction)
		: base((string)null)
	{
	}

	[Preserve]
	public void onBillingProgramAvailabilityResponse(AndroidJavaObject billingResult, AndroidJavaObject billingProgramAvailabilityDetails)
	{
	}
}
