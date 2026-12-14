using System;
using System.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.GoogleBilling.Interfaces;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing.GoogleBilling.Models;

internal sealed class BillingClient : BillingClientBase, IBillingClient, IBillingClientBase
{
	private readonly IUtil m_Util;

	private readonly ITelemetryDiagnostics m_TelemetryDiagnostics;

	private static AndroidJavaClass s_PendingPurchasesParamsClass;

	private static AndroidJavaClass s_QueryPurchasesParamsClass;

	private static AndroidJavaClass s_AndroidQueryProductDetailsParamsClassName;

	private static AndroidJavaClass s_AndroidProductClassName;

	private static AndroidJavaClass s_ProductDetailsParamsClass;

	private static AndroidJavaClass s_BillingFlowParamsClass;

	private static AndroidJavaClass s_SubscriptionUpdateParamsClass;

	private static AndroidJavaClass s_ConsumeParamsClass;

	private static AndroidJavaClass s_AcknowledgePurchaseParamsClass;

	internal BillingClient(IGooglePurchaseUpdatedListener googlePurchaseUpdatedListener, IUtil util, ITelemetryDiagnostics telemetryDiagnostics)
	{
	}

	public void QueryPurchasesAsync(string productType, Action<IGoogleBillingResult, IEnumerable<AndroidJavaObject>> onQueryPurchasesResponse)
	{
	}

	public void QueryProductDetailsAsync(List<string> products, string type, Action<IGoogleBillingResult, List<AndroidJavaObject>> onProductDetailsResponseAction)
	{
	}

	public AndroidJavaObject LaunchBillingFlow(AndroidJavaObject productDetails, string oldPurchaseToken, GooglePlayReplacementMode? replacementMode)
	{
		return null;
	}

	public void ConsumeAsync(string purchaseToken, Action<IGoogleBillingResult> onConsume)
	{
	}

	public void AcknowledgePurchase(string purchaseToken, Action<IGoogleBillingResult> onAcknowledge)
	{
	}

	private static AndroidJavaObject QueryPurchasesParams(string productType)
	{
		return null;
	}

	private static AndroidJavaClass GetQueryPurchasesParamsClass()
	{
		return null;
	}

	private static AndroidJavaObject QueryProductDetailsParams(List<string> products, string type)
	{
		return null;
	}

	private static AndroidJavaObject QueryProductDetailsParamsProductList(List<string> products, string type)
	{
		return null;
	}

	private static AndroidJavaObject QueryProductDetailsParamsProduct(string type, string product)
	{
		return null;
	}

	private static AndroidJavaClass GetProductParamsClass()
	{
		return null;
	}

	private static AndroidJavaClass GetProductDetailsParamsClass()
	{
		return null;
	}

	private AndroidJavaObject MakeBillingFlowParams(AndroidJavaObject productDetailsParamsList, string oldPurchaseToken, GooglePlayReplacementMode? replacementMode)
	{
		return null;
	}

	private static AndroidJavaClass GetBillingFlowParamClass()
	{
		return null;
	}

	private static AndroidJavaClass GetSubscriptionUpdateParamClass()
	{
		return null;
	}

	private static AndroidJavaObject BuildSubscriptionUpdateParams(string oldPurchaseToken, GooglePlayReplacementMode replacementMode)
	{
		return null;
	}

	private AndroidJavaObject SetObfuscatedProfileIdIfNeeded(AndroidJavaObject billingFlowParams)
	{
		return null;
	}

	private AndroidJavaObject SetObfuscatedAccountIdIfNeeded(AndroidJavaObject billingFlowParams)
	{
		return null;
	}

	private static AndroidJavaClass GetConsumeParamsClass()
	{
		return null;
	}

	private static AndroidJavaClass GetAcknowledgePurchaseParamsClass()
	{
		return null;
	}

	private static AndroidJavaObject PendingPurchasesParams()
	{
		return null;
	}

	private static AndroidJavaClass GetQueryProductDetailsParamsParamsClass()
	{
		return null;
	}

	private static AndroidJavaClass GetPendingPurchasesParamsClass()
	{
		return null;
	}
}
