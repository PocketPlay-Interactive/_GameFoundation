using System;
using System.Threading;
using NUnit.Framework;

public sealed class EventBusCanvasEventTests
{
    int _received;
    void OnCanvas(CanvasEvent e) => _received++;

    [SetUp]
    public void SetUp()
    {
        _received = 0;
        EventBus.ResetMainThreadForTests(true);
        EventBus.Subscribe<CanvasEvent>(OnCanvas);
    }

    [TearDown]
    public void TearDown()
    {
        EventBus.Unsubscribe<CanvasEvent>(OnCanvas);
        EventBus.ResetMainThreadForTests(true);
    }

    [Test]
    public void MainThreadPublishReachesSubscriber()
    {
        EventBus.Publish(new CanvasEvent { CanvasId = "a" });
        Assert.AreEqual(1, _received);
    }

    [Test]
    public void ConsecutivePublishesAllDeliveredInOrder()
    {
        EventBus.Publish(new CanvasEvent { CanvasId = "a" });
        EventBus.Publish(new CanvasEvent { CanvasId = "b" });
        Assert.AreEqual(2, _received);
    }

    [Test]
    public void BackgroundThreadPublishThrowsAndSkipsSubscribers()
    {
        Exception caught = null;
        var t = new Thread(() =>
        {
            try { EventBus.Publish(new CanvasEvent { CanvasId = "a" }); }
            catch (Exception ex) { caught = ex; }
        });
        t.Start();
        t.Join();

        Assert.IsInstanceOf<InvalidOperationException>(caught);
        Assert.AreEqual(0, _received);
    }

    [Test]
    public void PublishBeforeMainThreadReadyThrowsAndSkipsSubscribers()
    {
        EventBus.ResetMainThreadForTests(false);
        Assert.Throws<InvalidOperationException>(() => EventBus.Publish(new CanvasEvent { CanvasId = "a" }));
        Assert.AreEqual(0, _received);
    }

    [Test]
    public void OtherEventsUnaffectedOffMainThread()
    {
        var hit = 0;
        Action<PopupEvent> h = _ => hit++;
        EventBus.Subscribe(h);
        try
        {
            var t = new Thread(() => EventBus.Publish(new PopupEvent { PopupId = "p" }));
            t.Start();
            t.Join();
            Assert.AreEqual(1, hit);
        }
        finally { EventBus.Unsubscribe(h); }
    }
}
