class ReportView:

    def __init__(self, canvas, experiment):

        self.canvas = canvas
        self.experiment = experiment


    def draw(self, current_status):

        received = 0
        distance = 0


        if self.experiment.measurement:

            received = (
                self.experiment.measurement.received_energy
            )

            distance = (
                self.experiment.measurement.distance_efficiency
                * 100
            )


        if self.experiment.beam_angle is None:

            beam_angle_display = "--"

        else:

            beam_angle_display = (
                f"{self.experiment.beam_angle:.1f}°"
            )


        if current_status:

            system_state = "OPTIMIZING"

        elif self.experiment.run_number > 0:

            system_state = "COMPLETE"

        else:

            system_state = "READY"



        report = (

            "ENERGY FLOW\n"

            f"Source Energy: {self.experiment.light.power:.1f}\n"

            f"Mirror Efficiency: "
            f"{self.experiment.mirror.efficiency*100:.1f}%\n"

            f"Distance Efficiency: {distance:.1f}%\n"

            f"Received Energy: {received:.1f}\n"

            "\nSTATUS\n"

            f"Mirror Angle: "
            f"{self.experiment.mirror.angle:.1f}°\n"

            f"Beam Angle: {beam_angle_display}\n"

            f"Target Hit: {self.experiment.result}\n"

            "\nSYSTEM\n"

            f"State: {system_state}\n"

            f"Runs: {self.experiment.run_number}\n"

        )


        optimization_state = "READY"

        testing_angle = "--"
        current_energy = "--"
        best_angle = "--"
        best_energy = "--"


        if current_status:

            optimization_state = "RUNNING"

            testing_angle = (
                f"{current_status['testing_angle']}°"
            )

            current_energy = (
                f"{current_status['current_energy']:.1f}"
            )

            best_angle = (
                f"{current_status['best_angle']}°"
            )

            best_energy = (
                f"{current_status['best_energy']:.1f}"
            )


        elif (
            hasattr(
                self.experiment,
                "optimization_result"
            )
            and
            self.experiment.optimization_result is not None
        ):

            optimization_state = "COMPLETE"

            best_angle = (
                f"{self.experiment.optimization_result['angle']}°"
            )

            best_energy = (
                f"{self.experiment.optimization_result['energy']:.1f}"
            )

            testing_angle = best_angle
            current_energy = best_energy



        report += (

            "\nOPTIMIZATION\n"

            f"Status: {optimization_state}\n"

            f"Testing Angle: {testing_angle}\n"

            f"Current Energy: {current_energy}\n"

            f"Best Angle: {best_angle}\n"

            f"Best Energy: {best_energy}"

        )


        self.canvas.create_text(
            40,
            300,
            text=report,
            anchor="nw",
            font=("Arial", 10)
        )