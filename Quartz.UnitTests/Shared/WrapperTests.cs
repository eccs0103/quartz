using Quartz.Shared.Helpers;
using Shouldly;
using Xunit;

namespace Quartz.UnitTests.Shared;

public sealed class WrapperTests
{
	[Fact]
	public void Value_IsSharedThroughTheWrapper()
	{
		Wrapper<int> wrapper = new(1);
		Wrapper<int> alias = wrapper;

		alias.Value = 5;

		wrapper.Value.ShouldBe(5);
	}
}
