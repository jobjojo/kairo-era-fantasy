using System;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class LaunchExternalLinkResponseListener : AndroidJavaProxy
{
	private const string k_AndroidLaunchExternalLinkResponseListenerClassName = "com.android.billingclient.api.LaunchExternalLinkResponseListener";

	private readonly Action<IGoogleBillingResult> m_OnBillingProgramAvailabilityResponseAction;

	internal LaunchExternalLinkResponseListener(Action<IGoogleBillingResult> onLaunchExternalLinkResponseAction)
		: base((string)null)
	{
	}

	[Preserve]
	public void onLaunchExternalLinkResponse(AndroidJavaObject billingResult)
	{
	}
}
