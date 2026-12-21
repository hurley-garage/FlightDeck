import math


class ReflectionInteraction:

    def __init__(self):
        self.name = "Reflection"


    def execute(self, experiment):

        light = experiment.light
        mirror = experiment.mirror

        # Current incoming light angle
        incoming_angle = light.angle

        # Current mirror angle
        mirror_angle = mirror.angle

        # Simple reflection calculation
        outgoing_angle = (
            2 * mirror_angle
            - incoming_angle
        )

        # Normalize angle to 0-359 degrees
        outgoing_angle = outgoing_angle % 360

        # Store result in experiment
        experiment.beam_angle = outgoing_angle

        return outgoing_angle