using System;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class BillingProgramReportingDetailsListener : AndroidJavaProxy
{
	private const string k_AndroidBillingProgramReportingDetailsListenerClassName = "com.android.billingclient.api.BillingProgramReportingDetailsListener";

	private readonly Action<IGoogleBillingResult, string> m_OnCreateBillingProgramReportingDetailsResponseAction;

	internal BillingProgramReportingDetailsListener(Action<IGoogleBillingResult, string> onCreateBillingProgramReportingDetailsResponseAction)
		: base((string)null)
	{
	}

	[Preserve]
	public void onCreateBillingProgramReportingDetailsResponse(AndroidJavaObject billingResult, AndroidJavaObject billingProgramReportingDetails)
	{
	}
}
