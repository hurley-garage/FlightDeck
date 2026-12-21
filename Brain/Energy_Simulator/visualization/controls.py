import tkinter as tk


class Controls:

    def __init__(
        self,
        parent,
        experiment,
        angle_callback,
        optimize_callback,
        run_callback
    ):

        self.experiment = experiment

        self.angle_callback = angle_callback

        self.frame = tk.Frame(
            parent
        )

        self.frame.pack(
            side=tk.TOP
        )


        self.run_button = tk.Button(
            self.frame,
            text="Run Experiment",
            command=run_callback
        )

        self.run_button.pack(
            side=tk.LEFT,
            padx=10
        )


        self.optimize_button = tk.Button(
            self.frame,
            text="Optimize Mirror Angle",
            command=optimize_callback
        )

        self.optimize_button.pack(
            side=tk.LEFT,
            padx=20
        )


        self.reset_button = tk.Button(
            self.frame,
            text="Reset Experiment",
            command=self.reset_mirror
        )

        self.reset_button.pack(
            side=tk.LEFT
        )


    def reset_mirror(self):

        self.experiment.mirror.angle = 0


        if self.experiment.reflection:

            self.experiment.run(
                self.experiment.reflection
            )

        self.angle_callback(
            self.experiment.mirror.angle
        )