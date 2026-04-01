from django.test import TestCase
from django.utils import timezone
from .models import Question
import datetime


def create_question(question_text, days):
    time = timezone.now() + datetime.timedelta(days=days)
    return Question.objects.create(
        question_text=question_text,
        pub_date=time
    )


class QuestionModelTests(TestCase):

    def test_was_published_recently_with_future_question(self):
        time = timezone.now() + datetime.timedelta(days=30)
        future_question = Question(pub_date=time)
        self.assertIs(future_question.was_published_recently(), False)

    def test_was_published_recently_with_old_question(self):
        time = timezone.now() - datetime.timedelta(days=2)
        old_question = Question(pub_date=time)
        self.assertIs(old_question.was_published_recently(), False)

    def test_was_published_recently_with_recent_question(self):
        time = timezone.now() - datetime.timedelta(hours=1)
        recent_question = Question(pub_date=time)
        self.assertIs(recent_question.was_published_recently(), True)


class QuestionIndexViewTests(TestCase):

    def test_no_questions(self):
        response = self.client.get("/polls/")
        self.assertEqual(response.status_code, 200)
        self.assertContains(response, "No polls are available.")
        self.assertQuerySetEqual(
            response.context["latest_question_list"],
            [],
            transform=str
        )

    def test_past_question(self):
        create_question(question_text="Past question.", days=-30)
        response = self.client.get("/polls/")
        self.assertQuerySetEqual(
            response.context["latest_question_list"],
            ["Past question."],
            transform=str
        )

    def test_future_question(self):
        create_question(question_text="Future question.", days=30)
        response = self.client.get("/polls/")
        self.assertContains(response, "No polls are available.")
        self.assertQuerySetEqual(
            response.context["latest_question_list"],
            [],
            transform=str
        )

    def test_past_and_future_questions(self):
        create_question(question_text="Past question.", days=-30)
        create_question(question_text="Future question.", days=30)
        response = self.client.get("/polls/")
        self.assertQuerySetEqual(
            response.context["latest_question_list"],
            ["Past question."],
            transform=str
        )

    def test_two_past_questions(self):
        create_question(question_text="Past question 1.", days=-30)
        create_question(question_text="Past question 2.", days=-5)
        response = self.client.get("/polls/")
        self.assertQuerySetEqual(
            response.context["latest_question_list"],
            [
                "Past question 2.",
                "Past question 1.",
            ],
            transform=str
        )