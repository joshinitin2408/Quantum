import React, { useRef } from "react";
import * as Yup from "yup";
import CustomFormCreator, { CustomFormRef } from "../../../components/FormCreatorFormik/CustomFormCreator";

const MyForm = () => {
    const formRef = useRef<CustomFormRef>(null);

    const fields = [
        { name: "name", label: "Full Name", type: "text", colSize: "col-md-6" },
        { name: "email", label: "Email Address", type: "email", colSize: "col-md-6" },
        { name: "password", label: "Password", type: "password", colSize: "col-md-6" },
        { name: "age", label: "Age", type: "number", colSize: "col-md-6" },
        { name: "dob", label: "Date of Birth", type: "date", colSize: "col-md-6" },
        { name: "appointment_time", label: "Appointment Time", type: "time", colSize: "col-md-6" },
        { name: "bio", label: "Short Bio", type: "textarea", colSize: "col-md-12" },
        {
            name: "country",
            label: "Country",
            type: "select",
            options: [
                { label: "India", value: "india" },
                { label: "USA", value: "usa" },
                { label: "UK", value: "uk" },
            ],
            colSize: "col-md-6",
        },
        {
            name: "languages",
            label: "Languages Known",
            type: "multiselect",
            options: [
                { label: "English", value: "english" },
                { label: "Hindi", value: "hindi" },
                { label: "Spanish", value: "spanish" },
            ],
            colSize: "col-md-6",
        },
        {
            name: "gender",
            label: "Gender",
            type: "radio",
            options: [
                { label: "Male", value: "male" },
                { label: "Female", value: "female" },
                { label: "Other", value: "other" },
            ],
            colSize: "col-md-6",
        },
        {
            name: "hobbies",
            label: "Hobbies",
            type: "checkbox",
            options: [
                { label: "Reading", value: "reading" },
                { label: "Traveling", value: "traveling" },
                { label: "Gaming", value: "gaming" },
            ],
            colSize: "col-md-4",
        },
        { name: "resume", label: "Upload Resume", type: "file", colSize: "col-md-6" },
    ];

    const initialValues = {
        name: "",
        email: "",
        password: "",
        age: "",
        dob: "",
        appointment_time: "",
        bio: "",
        country: "",
        languages: [],
        gender: "",
        hobbies: [],
        resume: null,
    };

    const validationSchema = Yup.object({
        name: Yup.string().required("Name is required"),
        email: Yup.string().email("Invalid email").required("Email is required"),
        password: Yup.string().min(6, "Password must be at least 6 characters").required("Password is required"),
        age: Yup.number().required("Age is required").positive("Age must be positive"),
        dob: Yup.date().required("Date of Birth is required"),
        appointment_time: Yup.string().required("Time is required"),
        bio: Yup.string().min(10, "Bio should be at least 10 characters"),
        country: Yup.string().required("Please select a country"),
        languages: Yup.array().min(1, "Select at least one language"),
        gender: Yup.string().required("Gender is required"),
        hobbies: Yup.array().min(1, "Select at least one hobby"),
        resume: Yup.mixed().required("Resume is required"),
    });

    const handleSubmit = (values: any) => {
        console.log("Submitted Values:", values);
    };

    return (
        <>
            <CustomFormCreator
                ref={formRef}
                fields={fields}
                initialValues={initialValues}
                validationSchema={validationSchema}
                onSubmit={handleSubmit}
            />


            {/* // Call exposed methods from CustomFormCreator */}
            <button onClick={() => formRef.current?.submitForm()}>Submit Form</button>
            <button onClick={() => formRef.current?.resetForm()}>Reset Form</button>
            <button onClick={() => formRef.current?.getFormValues()}>getFormValues Form</button>

        </>
    );
};

export default MyForm;
