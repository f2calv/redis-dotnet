using CasCap.Hosting;

return await RedisSubscriberHost.RunAsync(args, typeof(Program).Assembly);
