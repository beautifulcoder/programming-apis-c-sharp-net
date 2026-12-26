# Runtime cleanup

After running examples, stop APIs, Azure Functions hosts and their workers, and
any Docker containers started for the task. Verify the processes have exited,
the relevant ports have no listeners, and the containers are stopped. Do not
assume closing or stopping a shell has stopped its child processes.
Keep stopped containers and images for reuse unless cleanup is requested.
