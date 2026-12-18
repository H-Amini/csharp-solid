using Xunit;

namespace Samples.SingleResponsibility
{
    public sealed class SingleResponsibilityTests
    {
        [Fact]
        public void Rounds_half_up()
        {
            Assert.Equal(51, Pricing.AfterDiscount(101, 0.5m));
        }

        [Fact]
        public void Receipt_has_unit()
        {
            Assert.Equal("Due: 90 cents", Receipt.Render(90));
        }
    }
}

namespace Samples.OpenClosed
{
    public sealed class OpenClosedTests
    {
        [Fact]
        public void Limit_is_inclusive()
        {
            Assert.True(new Approval(new Limit(50)).Allows(new Request(50, true)));
        }

        [Fact]
        public void Additional_rule_can_veto()
        {
            var gate = new Approval(new Limit(50), new VerifiedOnly());
            Assert.False(gate.Allows(new Request(50, false)));
        }

        [Fact]
        public void Missing_rules_deny()
        {
            Assert.False(new Approval().Allows(new Request(10, true)));
        }
    }
}

namespace Samples.LiskovSubstitution
{
    public sealed class LiskovSubstitutionTests
    {
        [Fact]
        public void Both_respect_missing_keys()
        {
            var items = new Dictionary<string, int> { ["A"] = 2 };
            IStock[] sources = [new IndexedStock(items), new ListedStock(items)];
            Assert.All(sources, source => Assert.Equal(0, source.Quantity("a")));
        }

        [Fact]
        public void Both_return_known_quantity()
        {
            var items = new Dictionary<string, int> { ["A"] = 2 };
            IStock[] sources = [new IndexedStock(items), new ListedStock(items)];
            Assert.All(sources, source => Assert.Equal(2, source.Quantity("A")));
        }
    }
}

namespace Samples.InterfaceSegregation
{
    public sealed class InterfaceSegregationTests
    {
        [Fact]
        public void Snapshot_requires_no_writer()
        {
            Assert.Equal("Open: 7", Dashboard.Render(new Snapshot(7)));
        }

        [Fact]
        public void Intake_updates_count()
        {
            var tickets = new Tickets();
            ITicketIntake intake = tickets;
            intake.Add("Question");
            Assert.Equal("Open: 1", Dashboard.Render(tickets));
        }
    }
}

namespace Samples.DependencyInversion
{
    public sealed class DependencyInversionTests
    {
        [Fact]
        public void Sends_on_day_three()
        {
            var buffer = new ReminderBuffer();
            new RenewalPolicy(buffer).Check("A", 3);
            Assert.Equal("A", Assert.Single(buffer.Sent));
        }

        [Fact]
        public void Skips_early_reminders()
        {
            var buffer = new ReminderBuffer();
            new RenewalPolicy(buffer).Check("A", 4);
            Assert.Empty(buffer.Sent);
        }
    }
}
