namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class SimulationTests : TestsBase
{
	[Test]
	public async Task Payment_CanBeSimulatedAndRead()
	{
		var order = await CreateOrderAsync();
		var started = await PayWithUpiAsync(order, SuccessfulUpi);

		var simulated = OkOrSkip(await Api.Simulation.SimulatePaymentAsync(new SimulateRequest
		{
			Entity = SimulateRequestEntity.Payments,
			EntityId = started.CfPaymentId,
			EntitySimulation = new EntitySimulationRequest { PaymentStatus = EntitySimulationRequestPaymentStatus.Success }
		}), "payment simulation");
		if (simulated.SimulationId != null)
			Ok(await Api.Simulation.GetSimulationAsync(simulated.SimulationId));
	}

	[Test]
	public async Task Settlement_CanBeSimulated()
	{
		var simulated = OkOrSkip(await Api.Simulation.SimulateSettlementAsync(new SimulateSettlementRequest { Status = SimulateSettlementRequestStatus.Success }), "settlement simulation");
		if (simulated.SimulationId != null)
			Ok(await Api.Simulation.GetSettlementSimulationAsync(simulated.SimulationId));
	}
}
